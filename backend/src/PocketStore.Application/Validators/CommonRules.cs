using FluentValidation;
using PocketStore.Application.Common;

namespace PocketStore.Application.Validators;

/// <summary>Reusable validation rules.</summary>
public static class CommonRules
{
    /// <summary>The longest email Identity stores.</summary>
    public const int EmailMaxLength = 256;

    /// <summary>The longest password accepted (limits hashing cost abuse).</summary>
    public const int PasswordMaxLength = 128;

    /// <summary>Requires a well-formed email.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(EmailMaxLength).EmailAddress();

    /// <summary>Requires the §6 password policy (D-025): ≥10 characters with upper, lower and digit.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty()
            .MinimumLength(10)
            .MaximumLength(PasswordMaxLength)
            .Must(p => p.Any(char.IsUpper) && p.Any(char.IsLower) && p.Any(char.IsDigit))
            .WithMessage("The password needs upper-case, lower-case and digit characters.");

    /// <summary>Requires a non-negative amount with at most 2 decimals.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, decimal> MoneyAmount<T>(this IRuleBuilder<T, decimal> rule) =>
        rule.GreaterThanOrEqualTo(0).LessThan(100_000_000m).Must(v => decimal.Round(v, 2) == v)
            .WithMessage("Amounts have at most 2 decimal places.");

    /// <summary>Requires a valid 1-based page.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, int> ValidPage<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThanOrEqualTo(1).LessThanOrEqualTo(10_000);

    /// <summary>Requires a page size between 1 and 50 (§6).</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder.</returns>
    public static IRuleBuilderOptions<T, int> ValidPageSize<T>(this IRuleBuilder<T, int> rule) =>
        rule.InclusiveBetween(1, Paging.MaxPageSize);
}
