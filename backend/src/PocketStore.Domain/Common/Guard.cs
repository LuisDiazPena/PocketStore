using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Common;

internal static class Guard
{
    public static string Required(string? value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{name} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainValidationException($"{name} must be at most {maxLength} characters.");
        }

        return trimmed;
    }

    public static string? Optional(string? value, string name, int maxLength)
    {
        return string.IsNullOrWhiteSpace(value) ? null : Required(value, name, maxLength);
    }

    public static Guid NotEmpty(Guid value, string name)
    {
        return value == Guid.Empty ? throw new DomainValidationException($"{name} is required.") : value;
    }

    public static decimal Amount(decimal value, string name)
    {
        if (value < 0)
        {
            throw new DomainValidationException($"{name} cannot be negative.");
        }

        // Amounts are stored as decimal(18,2); extra precision would be silently truncated by the database.
        if (decimal.Round(value, 2) != value)
        {
            throw new DomainValidationException($"{name} cannot have more than 2 decimal places.");
        }

        return value;
    }

    public static decimal PositiveAmount(decimal value, string name)
    {
        return Amount(value, name) == 0 ? throw new DomainValidationException($"{name} must be greater than zero.") : value;
    }

    public static int NonNegative(int value, string name)
    {
        return value < 0 ? throw new DomainValidationException($"{name} cannot be negative.") : value;
    }

    public static int Positive(int value, string name)
    {
        return value <= 0 ? throw new DomainValidationException($"{name} must be greater than zero.") : value;
    }
}
