namespace PocketStore.Domain.Common;

/// <summary>Monetary helpers shared by every pricing rule.</summary>
public static class Money
{
    /// <summary>Rounds an amount to 2 decimals using banker's rounding, the single rounding mode of the system.</summary>
    /// <param name="value">The amount to round.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.ToEven);
}
