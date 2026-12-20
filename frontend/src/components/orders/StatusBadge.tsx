import { useTranslation } from 'react-i18next';
import type { OrderStatus, PaymentStatus, VendorOrderStatus } from '../../api/types';

const TONES: Record<string, string> = {
  Pending: 'bg-amber-100 text-amber-900',
  Paid: 'bg-sky-100 text-sky-900',
  Processing: 'bg-sky-100 text-sky-900',
  Preparing: 'bg-indigo-100 text-indigo-900',
  Shipped: 'bg-violet-100 text-violet-900',
  Delivered: 'bg-green-100 text-green-900',
  Completed: 'bg-green-100 text-green-900',
  Cancelled: 'bg-red-100 text-red-900',
  Refunded: 'bg-slate-200 text-slate-900',
  Failed: 'bg-red-100 text-red-900',
};

/** Coloured, translated status pill for orders, sub-orders and payments. */
export function StatusBadge({ status, kind = 'order' }: { status: OrderStatus | VendorOrderStatus | PaymentStatus; kind?: 'order' | 'payment' }) {
  const { t } = useTranslation();
  return (
    <span className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-semibold ${TONES[status] ?? 'bg-surface'}`}>
      {t(kind === 'payment' ? `status.payment_${status}` : `status.${status}`)}
    </span>
  );
}
