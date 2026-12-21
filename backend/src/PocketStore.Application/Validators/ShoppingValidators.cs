using FluentValidation;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Application.Validators;

/// <summary>Validates <see cref="ProductSearchRequest"/>.</summary>
public sealed class ProductSearchRequestValidator : AbstractValidator<ProductSearchRequest>
{
    /// <summary>Initializes the rules.</summary>
    public ProductSearchRequestValidator()
    {
        RuleFor(r => r.Q).MaximumLength(100);
        RuleFor(r => r.MinPrice).GreaterThanOrEqualTo(0);
        RuleFor(r => r.MaxPrice).GreaterThanOrEqualTo(r => r.MinPrice ?? 0).When(r => r.MaxPrice is not null);
        RuleFor(r => r.Brands).Must(b => b.Length <= 20).WithMessage("At most 20 brands.");
        RuleForEach(r => r.Brands).MaximumLength(Product.BrandMaxLength);
        RuleFor(r => r.VendorIds).Must(v => v.Length <= 20).WithMessage("At most 20 vendors.");
        RuleFor(r => r.MinRating).InclusiveBetween(Review.MinRating, Review.MaxRating - 1);
        RuleFor(r => r.Sort).Must(s => s is null || ProductSort.All.Contains(s)).WithMessage("Unknown sort.");
        RuleFor(r => r.Page).ValidPage();
        RuleFor(r => r.PageSize).ValidPageSize();
    }
}

/// <summary>Validates <see cref="PageRequest"/>.</summary>
public sealed class PageRequestValidator : AbstractValidator<PageRequest>
{
    /// <summary>Initializes the rules.</summary>
    public PageRequestValidator()
    {
        RuleFor(r => r.Page).ValidPage();
        RuleFor(r => r.PageSize).ValidPageSize();
    }
}

/// <summary>Validates <see cref="AddCartItemRequest"/>.</summary>
public sealed class AddCartItemRequestValidator : AbstractValidator<AddCartItemRequest>
{
    /// <summary>Initializes the rules.</summary>
    public AddCartItemRequestValidator()
    {
        RuleFor(r => r.VariantId).NotEmpty();
        RuleFor(r => r.Quantity).InclusiveBetween(1, Cart.MaxQuantityPerItem);
    }
}

/// <summary>Validates <see cref="UpdateCartItemRequest"/>.</summary>
public sealed class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemRequest>
{
    /// <summary>Initializes the rules.</summary>
    public UpdateCartItemRequestValidator() => RuleFor(r => r.Quantity).InclusiveBetween(1, Cart.MaxQuantityPerItem);
}

/// <summary>Validates <see cref="MergeCartRequest"/>.</summary>
public sealed class MergeCartRequestValidator : AbstractValidator<MergeCartRequest>
{
    /// <summary>Initializes the rules.</summary>
    public MergeCartRequestValidator()
    {
        RuleFor(r => r.Items).NotNull().Must(i => i.Count <= 100).WithMessage("At most 100 guest cart lines.");
        RuleForEach(r => r.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.VariantId).NotEmpty();
            item.RuleFor(i => i.Quantity).InclusiveBetween(1, Cart.MaxQuantityPerItem);
        });
    }
}

/// <summary>Validates <see cref="QuoteRequest"/>.</summary>
public sealed class QuoteRequestValidator : AbstractValidator<QuoteRequest>
{
    /// <summary>Initializes the rules.</summary>
    public QuoteRequestValidator()
    {
        RuleFor(r => r.AddressId).NotEmpty();
        RuleFor(r => r.CouponCode).MaximumLength(Coupon.CodeMaxLength);
        RuleFor(r => r.Currency).IsInEnum();
    }
}

/// <summary>Validates <see cref="PlaceOrderRequest"/>.</summary>
public sealed class PlaceOrderRequestValidator : AbstractValidator<PlaceOrderRequest>
{
    /// <summary>Initializes the rules.</summary>
    /// <param name="clock">Clock used to reject expired cards.</param>
    public PlaceOrderRequestValidator(Interfaces.IClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        RuleFor(r => r.AddressId).NotEmpty();
        RuleFor(r => r.CouponCode).MaximumLength(Coupon.CodeMaxLength);
        RuleFor(r => r.Currency).IsInEnum();
        RuleFor(r => r.PaymentMethod).IsInEnum();
        RuleFor(r => r.Card).NotNull().When(r => r.PaymentMethod == PaymentMethod.MockCard)
            .WithMessage("Card details are required for card payments.");
        RuleFor(r => r.Card!).ChildRules(card =>
        {
            card.RuleFor(c => c.Number).NotEmpty().Matches(@"^[0-9 \-]{12,23}$").WithMessage("The card number is invalid.");
            card.RuleFor(c => c.Cvv).NotEmpty().Matches("^[0-9]{3,4}$").WithMessage("The security code is invalid.");
            card.RuleFor(c => c.HolderName).NotEmpty().MaximumLength(100);
            card.RuleFor(c => c.ExpiryMonth).InclusiveBetween(1, 12);
            card.RuleFor(c => c)
                .Must(c => new DateTime(c.ExpiryYear, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(c.ExpiryMonth) > clock.UtcNow)
                .When(c => c.ExpiryMonth is >= 1 and <= 12 && c.ExpiryYear is >= 2000 and <= 2100)
                .WithName("Card")
                .WithMessage("The card has expired.");
            card.RuleFor(c => c.ExpiryYear).InclusiveBetween(2000, 2100);
        }).When(r => r.PaymentMethod == PaymentMethod.MockCard && r.Card is not null);
    }
}
