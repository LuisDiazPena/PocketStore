using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Tests.Services;

public class VendorOrderTransitionsTests
{
    [Theory]
    [InlineData(VendorOrderStatus.Pending, VendorOrderStatus.Paid, StatusActor.System, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Pending, VendorOrderStatus.Preparing, StatusActor.Vendor, PaymentMethod.CashOnDelivery)]
    [InlineData(VendorOrderStatus.Pending, VendorOrderStatus.Cancelled, StatusActor.Customer, PaymentMethod.CashOnDelivery)]
    [InlineData(VendorOrderStatus.Paid, VendorOrderStatus.Cancelled, StatusActor.Customer, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Paid, VendorOrderStatus.Preparing, StatusActor.Vendor, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Preparing, VendorOrderStatus.Shipped, StatusActor.Vendor, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Preparing, VendorOrderStatus.Cancelled, StatusActor.Admin, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Preparing, VendorOrderStatus.Cancelled, StatusActor.Vendor, PaymentMethod.CashOnDelivery)]
    [InlineData(VendorOrderStatus.Shipped, VendorOrderStatus.Delivered, StatusActor.Vendor, PaymentMethod.CashOnDelivery)]
    public void Allowed_transitions(VendorOrderStatus from, VendorOrderStatus to, StatusActor actor, PaymentMethod method)
    {
        Assert.True(VendorOrderTransitions.IsAllowed(from, to, actor, method));
    }

    [Theory]
    [InlineData(VendorOrderStatus.Pending, VendorOrderStatus.Preparing, StatusActor.Vendor, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Pending, VendorOrderStatus.Paid, StatusActor.Vendor, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Pending, VendorOrderStatus.Paid, StatusActor.System, PaymentMethod.CashOnDelivery)]
    [InlineData(VendorOrderStatus.Preparing, VendorOrderStatus.Cancelled, StatusActor.Customer, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Shipped, VendorOrderStatus.Cancelled, StatusActor.Admin, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Shipped, VendorOrderStatus.Delivered, StatusActor.Customer, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Delivered, VendorOrderStatus.Cancelled, StatusActor.Admin, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Cancelled, VendorOrderStatus.Pending, StatusActor.Admin, PaymentMethod.MockCard)]
    [InlineData(VendorOrderStatus.Paid, VendorOrderStatus.Shipped, StatusActor.Vendor, PaymentMethod.MockCard)]
    public void Rejected_transitions_throw(VendorOrderStatus from, VendorOrderStatus to, StatusActor actor, PaymentMethod method)
    {
        Assert.False(VendorOrderTransitions.IsAllowed(from, to, actor, method));
        Assert.Throws<InvalidStatusTransitionException>(() => VendorOrderTransitions.EnsureAllowed(from, to, actor, method));
    }
}
