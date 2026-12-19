using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Entities;

/// <summary>An admin-created discount code. Usage is incremented atomically by the checkout transaction.</summary>
public sealed class Coupon : Entity
{
    /// <summary>Minimum code length.</summary>
    public const int CodeMinLength = 3;

    /// <summary>Maximum code length.</summary>
    public const int CodeMaxLength = 32;

    private Coupon()
    {
        Code = string.Empty;
    }

    /// <summary>Gets the unique upper-case code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets how the value applies.</summary>
    public CouponType Type { get; private set; }

    /// <summary>Gets the percentage or fixed DOP amount.</summary>
    public decimal Value { get; private set; }

    /// <summary>Gets the minimum order subtotal, if any.</summary>
    public decimal? MinOrderAmount { get; private set; }

    /// <summary>Gets the UTC start of validity (inclusive).</summary>
    public DateTime StartsAt { get; private set; }

    /// <summary>Gets the UTC end of validity (exclusive).</summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>Gets the maximum number of redemptions, if any.</summary>
    public int? UsageLimit { get; private set; }

    /// <summary>Gets the number of redemptions so far.</summary>
    public int UsedCount { get; private set; }

    /// <summary>Gets a value indicating whether the coupon is enabled.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Creates an active coupon.</summary>
    /// <param name="code">Code; normalized to upper case.</param>
    /// <param name="type">Percentage or fixed amount.</param>
    /// <param name="value">Percentage (0–100] or positive DOP amount.</param>
    /// <param name="minOrderAmount">Optional minimum subtotal.</param>
    /// <param name="startsAt">UTC start (inclusive).</param>
    /// <param name="expiresAt">UTC end (exclusive); after <paramref name="startsAt"/>.</param>
    /// <param name="usageLimit">Optional positive redemption limit.</param>
    /// <returns>The coupon.</returns>
    public static Coupon Create(
        string code,
        CouponType type,
        decimal value,
        decimal? minOrderAmount,
        DateTime startsAt,
        DateTime expiresAt,
        int? usageLimit)
    {
        var coupon = new Coupon { Code = NormalizeCode(code), IsActive = true };
        coupon.Update(type, value, minOrderAmount, startsAt, expiresAt, usageLimit);
        return coupon;
    }

    /// <summary>Normalizes and validates a coupon code: trimmed, upper case, letters, digits, '-' or '_'.</summary>
    /// <param name="code">Raw code.</param>
    /// <returns>The normalized code.</returns>
    /// <exception cref="DomainValidationException">The code is malformed.</exception>
    public static string NormalizeCode(string? code)
    {
        var normalized = (code ?? string.Empty).Trim().ToUpperInvariant();
        var valid = normalized.Length is >= CodeMinLength and <= CodeMaxLength
                    && normalized.All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c) || c is '-' or '_');
        return valid
            ? normalized
            : throw new DomainValidationException($"Coupon codes have {CodeMinLength}–{CodeMaxLength} letters, digits, '-' or '_'.");
    }

    /// <summary>Updates the terms of the coupon.</summary>
    /// <param name="type">Percentage or fixed amount.</param>
    /// <param name="value">Percentage (0–100] or positive DOP amount.</param>
    /// <param name="minOrderAmount">Optional minimum subtotal.</param>
    /// <param name="startsAt">UTC start (inclusive).</param>
    /// <param name="expiresAt">UTC end (exclusive).</param>
    /// <param name="usageLimit">Optional positive limit, not below <see cref="UsedCount"/>.</param>
    /// <exception cref="DomainValidationException">A value is out of range.</exception>
    public void Update(CouponType type, decimal value, decimal? minOrderAmount, DateTime startsAt, DateTime expiresAt, int? usageLimit)
    {
        Guard.PositiveAmount(value, nameof(Value));
        if (type == CouponType.Percentage && value > 100)
        {
            throw new DomainValidationException("A percentage coupon cannot exceed 100.");
        }

        if (expiresAt <= startsAt)
        {
            throw new DomainValidationException("A coupon must expire after it starts.");
        }

        if (usageLimit is not null && (usageLimit <= 0 || usageLimit < UsedCount))
        {
            throw new DomainValidationException("The usage limit must be positive and not below the current usage.");
        }

        Type = type;
        Value = value;
        MinOrderAmount = minOrderAmount is null ? null : Guard.Amount(minOrderAmount.Value, nameof(MinOrderAmount));
        StartsAt = startsAt;
        ExpiresAt = expiresAt;
        UsageLimit = usageLimit;
    }

    /// <summary>Enables the coupon.</summary>
    public void Activate() => IsActive = true;

    /// <summary>Disables the coupon.</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>Checks the validity rules (SPEC §5) for an order.</summary>
    /// <param name="subtotal">Order subtotal before discount.</param>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <returns>The first rule that fails, or <see langword="null"/> when the coupon applies.</returns>
    public CouponRejectionReason? GetRejectionReason(decimal subtotal, DateTime utcNow) => this switch
    {
        { IsActive: false } => CouponRejectionReason.Inactive,
        _ when utcNow < StartsAt => CouponRejectionReason.NotStarted,
        _ when utcNow >= ExpiresAt => CouponRejectionReason.Expired,
        _ when UsageLimit is not null && UsedCount >= UsageLimit => CouponRejectionReason.UsageLimitReached,
        _ when MinOrderAmount is not null && subtotal < MinOrderAmount => CouponRejectionReason.MinimumNotMet,
        _ => null,
    };

    /// <summary>Returns the discount rule after checking validity.</summary>
    /// <param name="subtotal">Order subtotal before discount.</param>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <returns>The discount to pass to <see cref="OrderPricingCalculator"/>.</returns>
    /// <exception cref="CouponNotApplicableException">The coupon is not valid for this order.</exception>
    public Discount ToDiscount(decimal subtotal, DateTime utcNow)
    {
        var reason = GetRejectionReason(subtotal, utcNow);
        return reason is null ? new Discount(Type, Value) : throw new CouponNotApplicableException(Code, reason.Value);
    }
}
