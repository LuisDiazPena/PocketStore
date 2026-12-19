using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Services;

/// <summary>The vendor-order state machine (SPEC §5): which transitions exist and who may perform them.</summary>
public static class VendorOrderTransitions
{
    /// <summary>Determines whether an actor may move a vendor order between two statuses.</summary>
    /// <param name="from">Current status.</param>
    /// <param name="to">Requested status.</param>
    /// <param name="actor">Who requests the change.</param>
    /// <param name="paymentMethod">Payment method of the parent order.</param>
    /// <returns><see langword="true"/> when the transition is allowed.</returns>
    public static bool IsAllowed(VendorOrderStatus from, VendorOrderStatus to, StatusActor actor, PaymentMethod paymentMethod) =>
        (from, to) switch
        {
            (VendorOrderStatus.Pending, VendorOrderStatus.Paid) =>
                actor == StatusActor.System && paymentMethod == PaymentMethod.MockCard,
            (VendorOrderStatus.Pending, VendorOrderStatus.Preparing) =>
                actor == StatusActor.Vendor && paymentMethod == PaymentMethod.CashOnDelivery,
            (VendorOrderStatus.Pending or VendorOrderStatus.Paid, VendorOrderStatus.Cancelled) =>
                actor is StatusActor.Customer or StatusActor.Vendor or StatusActor.Admin,
            (VendorOrderStatus.Paid, VendorOrderStatus.Preparing) => actor == StatusActor.Vendor,
            (VendorOrderStatus.Preparing, VendorOrderStatus.Shipped) => actor == StatusActor.Vendor,
            (VendorOrderStatus.Preparing, VendorOrderStatus.Cancelled) => actor is StatusActor.Vendor or StatusActor.Admin,
            (VendorOrderStatus.Shipped, VendorOrderStatus.Delivered) => actor == StatusActor.Vendor,
            _ => false,
        };

    /// <summary>Throws when the transition is not allowed.</summary>
    /// <param name="from">Current status.</param>
    /// <param name="to">Requested status.</param>
    /// <param name="actor">Who requests the change.</param>
    /// <param name="paymentMethod">Payment method of the parent order.</param>
    /// <exception cref="InvalidStatusTransitionException">The transition is not allowed for this actor.</exception>
    public static void EnsureAllowed(VendorOrderStatus from, VendorOrderStatus to, StatusActor actor, PaymentMethod paymentMethod)
    {
        if (!IsAllowed(from, to, actor, paymentMethod))
        {
            throw new InvalidStatusTransitionException("Vendor order", from.ToString(), to.ToString());
        }
    }
}
