using PocketStore.Domain.Enums;
using PocketStore.Domain.Services;
using S = PocketStore.Domain.Enums.VendorOrderStatus;

namespace PocketStore.Domain.Tests.Services;

public class OrderStatusPolicyTests
{
    [Theory]
    [InlineData(OrderStatus.Cancelled, S.Cancelled, S.Cancelled)]
    [InlineData(OrderStatus.Completed, S.Delivered, S.Cancelled)]
    [InlineData(OrderStatus.Completed, S.Delivered, S.Delivered)]
    [InlineData(OrderStatus.Pending, S.Pending, S.Pending)]
    [InlineData(OrderStatus.Processing, S.Pending, S.Paid)]
    [InlineData(OrderStatus.Processing, S.Pending, S.Cancelled)]
    [InlineData(OrderStatus.Processing, S.Shipped, S.Delivered)]
    public void Derives_parent_status(OrderStatus expected, params S[] statuses)
    {
        Assert.Equal(expected, OrderStatusPolicy.Derive(statuses));
    }

    [Fact]
    public void Empty_sub_orders_are_rejected()
    {
        Assert.Throws<ArgumentException>(() => OrderStatusPolicy.Derive([]));
    }
}
