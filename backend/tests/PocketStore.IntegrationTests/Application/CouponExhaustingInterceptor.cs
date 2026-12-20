using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace PocketStore.IntegrationTests.Application;

/// <summary>
/// Simulates another shopper using the last coupon slot between the stock update and the coupon update of a
/// checkout, by exhausting the coupon from a separate connection when the first stock UPDATE runs.
/// </summary>
internal sealed class CouponExhaustingInterceptor : DbCommandInterceptor
{
    private int _armed;

    public string CouponCode { get; set; } = string.Empty;

    public void Arm() => Interlocked.Exchange(ref _armed, 1);

    public override async ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (command.CommandText.Contains("[ProductVariants]", StringComparison.Ordinal)
            && command.CommandText.Contains("[Stock]", StringComparison.Ordinal)
            && Interlocked.Exchange(ref _armed, 0) == 1)
        {
            await using var connection = new SqlConnection(eventData.Context!.Database.GetConnectionString());
            await connection.OpenAsync(cancellationToken);
            await using var exhaust = connection.CreateCommand();
            exhaust.CommandText = "UPDATE [Coupons] SET [UsedCount] = [UsageLimit] WHERE [Code] = @code";
            exhaust.Parameters.AddWithValue("@code", CouponCode);
            await exhaust.ExecuteNonQueryAsync(cancellationToken);
        }

        return result;
    }
}
