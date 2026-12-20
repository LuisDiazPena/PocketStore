using PocketStore.Domain.Enums;

namespace PocketStore.Infrastructure.Persistence.Seed;

/// <summary>
/// Reference data seeded in every environment: category tree, welcome coupon and exchange rate.
/// </summary>
internal static class ReferenceData
{
    /// <summary>Initial USD→DOP rate; admins edit it afterwards in store settings.</summary>
    public const decimal UsdToDopRate = 63.00m;

    public static readonly IReadOnlyList<(string Name, string[] Children)> Categories =
    [
        ("Electrónica", ["Celulares", "Computadoras", "Audio", "Relojes inteligentes"]),
        ("Hogar y Cocina", ["Cocina", "Muebles"]),
        ("Moda", ["Calzado", "Ropa", "Accesorios de moda"]),
    ];

    public static readonly WelcomeCoupon Welcome = new(
        "BIENVENIDO10",
        CouponType.Percentage,
        10m,
        new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        // Expiry is exclusive, so the coupon stays valid through 2027-12-31.
        new DateTime(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        100);

    internal sealed record WelcomeCoupon(
        string Code,
        CouponType Type,
        decimal Value,
        DateTime StartsAt,
        DateTime ExpiresAt,
        int UsageLimit);
}
