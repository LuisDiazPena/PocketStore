using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace PocketStore.Infrastructure.Persistence.Converters;

/// <summary>
/// Marks values read from <c>datetime2</c> as UTC so they serialize with a <c>Z</c> suffix.
/// </summary>
public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    /// <summary>
    /// Initializes the converter.
    /// </summary>
    public UtcDateTimeConverter()
        : base(
            value => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
    {
    }
}
