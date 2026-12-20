import { CheckCircle2, Circle, XCircle } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { toApiError } from '../../api/errors';
import type { VendorOrder, VendorOrderStatus } from '../../api/types';
import { ProductImage } from '../../components/catalog/ProductImage';
import { AmountsBreakdown } from '../../components/orders/AmountsBreakdown';
import { StatusBadge } from '../../components/orders/StatusBadge';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { useDateTime } from '../../lib/useMoney';
import { CUSTOMER_CANCELLABLE, useCancelVendorOrder } from './useOrders';

const PROGRESS: VendorOrderStatus[] = ['Pending', 'Paid', 'Preparing', 'Shipped', 'Delivered'];

function Timeline({ history }: { history: VendorOrder['history'] }) {
  const { t } = useTranslation();
  const date = useDateTime();
  return (
    <ol className="space-y-2 border-l-2 border-navy-700/15 pl-4 text-sm" aria-label={t('orders.timeline')}>
      {history.map((h, i) => (
        <li key={`${h.to}-${i}`} className="relative">
          <span className="absolute -left-[1.4rem] top-0.5 bg-white">
            {h.to === 'Cancelled' ? (
              <XCircle className="size-4 text-red-700" aria-hidden="true" />
            ) : i === history.length - 1 ? (
              <CheckCircle2 className="size-4 text-green-700" aria-hidden="true" />
            ) : (
              <Circle className="size-4 text-navy-700/50" aria-hidden="true" />
            )}
          </span>
          <span className="font-medium">{t(`status.${h.to}`)}</span>{' '}
          <time dateTime={h.at} className="text-navy-700">{date(h.at)}</time>
          {h.note && <span className="block text-xs text-navy-700">{h.note}</span>}
        </li>
      ))}
    </ol>
  );
}

function ProgressBar({ status }: { status: VendorOrderStatus }) {
  const { t } = useTranslation();
  if (status === 'Cancelled') return null;
  const reached = PROGRESS.indexOf(status);
  return (
    <ol className="flex text-[11px] sm:text-xs" aria-label={t('orders.progress')}>
      {PROGRESS.map((s, i) => (
        <li key={s} className="flex-1" aria-current={i === reached ? 'step' : undefined}>
          <div className={`h-1.5 ${i <= reached ? 'bg-green-600' : 'bg-navy-700/15'} ${i === 0 ? 'rounded-l-full' : ''} ${i === PROGRESS.length - 1 ? 'rounded-r-full' : ''}`} />
          <span className={`mt-1 block text-center ${i <= reached ? 'font-semibold' : 'text-navy-700/70'}`}>{t(`status.${s}`)}</span>
        </li>
      ))}
    </ol>
  );
}

/** Props of {@link VendorOrderCard}. */
export interface VendorOrderCardProps {
  orderId: string;
  vendorOrder: VendorOrder;
  money: (amountDop: number) => string;
}

/** A vendor sub-order: progress, items, amounts, status timeline and customer cancel (§5). */
export function VendorOrderCard({ orderId, vendorOrder: vo, money }: VendorOrderCardProps) {
  const { t } = useTranslation();
  const cancel = useCancelVendorOrder();
  const canCancel = CUSTOMER_CANCELLABLE.includes(vo.status);
  const onCancel = () => {
    if (window.confirm(t('orders.cancelConfirm', { vendor: vo.vendorName }))) cancel.mutate({ orderId, vendorOrderId: vo.id });
  };
  return (
    <section aria-labelledby={`vo-${vo.id}`} className="space-y-4 rounded-lg bg-white p-4 shadow-sm">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <h3 id={`vo-${vo.id}`} className="font-semibold">{t('product.soldBy', { vendor: vo.vendorName })}</h3>
        <StatusBadge status={vo.status} />
      </div>
      <ProgressBar status={vo.status} />
      <div className="grid gap-4 md:grid-cols-[1fr_16rem]">
        <ul className="divide-y divide-navy-700/10">
          {vo.items.map((item) => (
            <li key={item.id} className="flex gap-3 py-2 text-sm">
              <ProductImage src={item.imageUrl} alt="" className="size-16 shrink-0 rounded" />
              <div className="flex-1">
                <p className="font-medium">{item.productName}</p>
                <p className="text-navy-700">{item.variantLabel} · {t('checkout.qty', { count: item.quantity })}</p>
                <p className="text-xs text-navy-700/70">SKU {item.sku}</p>
              </div>
              <p className="font-medium">{money(item.lineTotal)}</p>
            </li>
          ))}
        </ul>
        <div className="space-y-3">
          <AmountsBreakdown amounts={vo.amounts} format={money} totalLabel={t('amounts.vendorTotal')} />
          <Timeline history={vo.history} />
          {canCancel && (
            <Button type="button" variant="secondary" className="w-full" isLoading={cancel.isPending} onClick={onCancel}>
              {t('orders.cancel')}
            </Button>
          )}
          {cancel.error && <Alert>{toApiError(cancel.error).status === 409 ? t('orders.cancelConflict') : t('auth.genericError')}</Alert>}
        </div>
      </div>
    </section>
  );
}
