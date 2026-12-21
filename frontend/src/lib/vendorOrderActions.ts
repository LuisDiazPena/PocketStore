import type { PaymentMethod, VendorOrderStatus } from '../api/types';

/**
 * Statuses a vendor may move a sub-order to, mirroring `VendorOrderTransitions` for the Vendor actor (D-007).
 * Card orders wait in Pending until the system marks them Paid; COD orders go straight to Preparing.
 * @param status - Current status.
 * @param paymentMethod - Parent order payment method.
 * @returns Allowed targets, the forward step first.
 */
export function vendorNextStatuses(status: VendorOrderStatus, paymentMethod: PaymentMethod): VendorOrderStatus[] {
  switch (status) {
    case 'Pending':
      return paymentMethod === 'CashOnDelivery' ? ['Preparing', 'Cancelled'] : ['Cancelled'];
    case 'Paid':
      return ['Preparing', 'Cancelled'];
    case 'Preparing':
      return ['Shipped', 'Cancelled'];
    case 'Shipped':
      return ['Delivered'];
    default:
      return [];
  }
}
