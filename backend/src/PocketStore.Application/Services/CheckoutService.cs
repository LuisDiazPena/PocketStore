using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Services;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Application.Services;

/// <summary>Quote and order placement (§5 checkout transaction). Client amounts are never trusted.</summary>
public sealed class CheckoutService(
    ICartRepository carts,
    ICatalogQueries catalog,
    IAddressRepository addresses,
    ICouponRepository coupons,
    IStoreSettingsRepository settingsRepository,
    IProductRepository products,
    IOrderRepository orders,
    IVendorRepository vendors,
    IUnitOfWork unitOfWork,
    IClock clock)
{
    /// <summary>Gets the placeholder used when a product has no image, because order lines require one.</summary>
    public const string PlaceholderImageUrl = "https://placehold.co/800x800?text=PocketStore";

    /// <summary>Prices the caller's cart for an address, coupon and display currency.</summary>
    /// <param name="customerId">Caller.</param>
    /// <param name="request">Quote parameters (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The authoritative breakdown.</returns>
    /// <exception cref="NotFoundException">The address does not belong to the caller.</exception>
    /// <exception cref="RequestValidationException">Empty cart or unknown coupon.</exception>
    /// <exception cref="ConflictException">An item is unavailable or short of stock.</exception>
    public async Task<QuoteDto> QuoteAsync(Guid customerId, QuoteRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var context = await BuildAsync(customerId, request.AddressId, request.CouponCode, cancellationToken);
        return ToQuoteDto(context, request.Currency);
    }

    /// <summary>
    /// Places the order in one transaction: recompute, take stock atomically, redeem the coupon atomically,
    /// create the order, run the mock payment and clear the cart. A repeated idempotency key returns the existing order.
    /// </summary>
    /// <param name="customerId">Caller.</param>
    /// <param name="idempotencyKey">Value of the <c>Idempotency-Key</c> header.</param>
    /// <param name="request">Placement data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The placed (or previously placed) order.</returns>
    /// <exception cref="RequestValidationException">Missing key, empty cart, unknown coupon or invalid card.</exception>
    /// <exception cref="ConflictException">Stock or coupon ran out; nothing was changed.</exception>
    /// <exception cref="PaymentDeclinedException">The card was declined; nothing was changed.</exception>
    public async Task<OrderDetailDto> PlaceOrderAsync(
        Guid customerId,
        string? idempotencyKey,
        PlaceOrderRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var key = NormalizeKey(idempotencyKey);
        var existing = await orders.FindByIdempotencyKeyAsync(customerId, key, cancellationToken);
        if (existing is not null)
        {
            return await ToDetailAsync(existing, cancellationToken);
        }

        var card = AuthorizeCard(request);
        Order order;
        try
        {
            order = await unitOfWork.ExecuteInTransactionAsync(ct => PlaceInTransactionAsync(customerId, key, request, card, ct), cancellationToken);
        }
        catch (DuplicateKeyException)
        {
            // A concurrent request with the same key won the race; answer with its order.
            order = await orders.FindByIdempotencyKeyAsync(customerId, key, cancellationToken) ?? throw new ConflictException("The order could not be placed; please retry.");
        }

        return await ToDetailAsync(order, cancellationToken);
    }

    private async Task<Order> PlaceInTransactionAsync(
        Guid customerId,
        string key,
        PlaceOrderRequest request,
        CardAuthorization? card,
        CancellationToken cancellationToken)
    {
        var context = await BuildAsync(customerId, request.AddressId, request.CouponCode, cancellationToken);
        foreach (var line in context.Quote.Vendors.SelectMany(v => v.Lines))
        {
            if (!await products.TryDecreaseStockAsync(line.VariantId, line.Quantity, cancellationToken))
            {
                var variant = context.Variants[line.VariantId];
                throw new ConflictException($"{variant.ProductName} ({variant.Label}) is out of stock or no longer available.");
            }
        }

        var now = clock.UtcNow;
        if (context.Coupon is not null && !await coupons.TryRedeemAsync(context.Coupon.Id, now, cancellationToken))
        {
            throw new ConflictException($"Coupon {context.Coupon.Code} is no longer available.");
        }

        var placement = new OrderPlacement(
            OrderNumberGenerator.Generate(now),
            customerId,
            key,
            request.PaymentMethod,
            context.Address,
            context.Coupon?.Code,
            context.Settings.TaxRate,
            context.Settings.UsdToDopRate,
            request.Currency);
        var snapshots = context.Variants.Values.ToDictionary(
            v => v.VariantId,
            v => new OrderItemSnapshot(v.ProductName, v.Label, v.Sku, v.ImageUrl ?? PlaceholderImageUrl));
        var order = Order.Place(placement, context.Quote, snapshots, now);
        orders.Add(order);
        if (context.Coupon is not null)
        {
            coupons.AddRedemption(CouponRedemption.Create(context.Coupon.Id, order.Id, customerId));
        }

        if (card is not null)
        {
            if (card.Outcome == CardAuthorizationOutcome.Declined)
            {
                throw new PaymentDeclinedException();
            }

            order.ConfirmCardPayment(card.Last4!, card.Brand!, now);
        }

        context.Cart.Clear();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return order;
    }

    private async Task<CheckoutContext> BuildAsync(Guid customerId, Guid addressId, string? couponCode, CancellationToken cancellationToken)
    {
        var address = await addresses.GetAsync(addressId, customerId, cancellationToken) ?? throw new NotFoundException("Address");
        var cart = await carts.GetByUserAsync(customerId, cancellationToken);
        if (cart is null || cart.Items.Count == 0)
        {
            throw new RequestValidationException("cart", "The cart is empty.");
        }

        var variants = await catalog.GetVariantSnapshotsAsync(cart.Items.Select(i => i.VariantId).ToList(), cancellationToken);
        var lines = new List<PricingLine>();
        foreach (var item in cart.Items)
        {
            if (!variants.TryGetValue(item.VariantId, out var variant) || !variant.IsPurchasable || variant.Stock < item.Quantity)
            {
                var name = variant is null ? "An item" : $"{variant.ProductName} ({variant.Label})";
                throw new ConflictException($"{name} is out of stock or no longer available.");
            }

            lines.Add(new PricingLine(variant.VendorId, variant.VariantId, variant.Price, item.Quantity));
        }

        var settings = await settingsRepository.GetAsync(cancellationToken);
        var subtotal = OrderPricingCalculator.Calculate(lines, settings.ToPricingSettings(), null).Subtotal;
        Coupon? coupon = null;
        Discount? discount = null;
        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            coupon = await coupons.GetByCodeAsync(Coupon.NormalizeCode(couponCode), cancellationToken)
                ?? throw new RequestValidationException("couponCode", "The coupon does not exist.");
            discount = coupon.ToDiscount(subtotal, clock.UtcNow);
        }

        var quote = OrderPricingCalculator.Calculate(lines, settings.ToPricingSettings(), discount);
        return new CheckoutContext(cart, address.ToShippingAddress(), variants, settings, coupon, quote);
    }

    private static CardAuthorization? AuthorizeCard(PlaceOrderRequest request)
    {
        if (request.PaymentMethod != PaymentMethod.MockCard)
        {
            return null;
        }

        var card = MockCardAuthorizer.Authorize(request.Card?.Number);
        return card.Outcome == CardAuthorizationOutcome.Invalid
            ? throw new RequestValidationException("card.number", "The card number is invalid.")
            : card;
    }

    private static string NormalizeKey(string? idempotencyKey)
    {
        var key = idempotencyKey?.Trim() ?? string.Empty;
        var valid = key.Length is >= 8 and <= Order.IdempotencyKeyMaxLength
                    && key.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
        return valid
            ? key
            : throw new RequestValidationException("Idempotency-Key", "The Idempotency-Key header must have 8–64 letters, digits, '-' or '_'.");
    }

    private async Task<OrderDetailDto> ToDetailAsync(Order order, CancellationToken cancellationToken)
    {
        var names = await vendors.GetNamesAsync(order.VendorOrders.Select(v => v.VendorId).ToList(), cancellationToken);
        return order.ToDetailDto(names);
    }

    private static QuoteDto ToQuoteDto(CheckoutContext context, DisplayCurrency currency)
    {
        var quote = context.Quote;
        var rate = context.Settings.UsdToDopRate;
        var amounts = new AmountsDto(quote.Subtotal, quote.DiscountTotal, quote.ShippingTotal, quote.TaxTotal, quote.GrandTotal);
        var display = currency == DisplayCurrency.USD
            ? new AmountsDto(
                OrderPricingCalculator.ToUsd(quote.Subtotal, rate),
                OrderPricingCalculator.ToUsd(quote.DiscountTotal, rate),
                OrderPricingCalculator.ToUsd(quote.ShippingTotal, rate),
                OrderPricingCalculator.ToUsd(quote.TaxTotal, rate),
                OrderPricingCalculator.ToUsd(quote.GrandTotal, rate))
            : amounts;
        var vendors = quote.Vendors
            .Select(v =>
            {
                var lines = v.Lines.Select(l =>
                {
                    var variant = context.Variants[l.VariantId];
                    return new QuoteLineDto(l.VariantId, variant.ProductName, variant.Label, variant.ImageUrl, l.UnitPrice, l.Quantity, l.LineTotal);
                }).ToList();
                var vendorName = context.Variants[v.Lines[0].VariantId].VendorName;
                return new VendorQuoteDto(v.VendorId, vendorName, lines, new AmountsDto(v.Subtotal, v.DiscountAllocated, v.Shipping, v.Tax, v.Total));
            })
            .ToList();
        return new QuoteDto(vendors, amounts, display, currency, rate, context.Settings.TaxRate, context.Coupon?.Code);
    }

    private sealed record CheckoutContext(
        Cart Cart,
        ShippingAddress Address,
        IReadOnlyDictionary<Guid, VariantSnapshot> Variants,
        StoreSettings Settings,
        Coupon? Coupon,
        PriceQuote Quote);
}
