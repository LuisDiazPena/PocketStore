import type { ReactNode } from 'react';
import { useTranslation } from 'react-i18next';
import { Link, useParams } from 'react-router';
import { toApiError } from '../../api/errors';
import type { OrderDetail } from '../../api/types';
import { NotFoundPage } from '../../app/StaticPages';
import { AmountsBreakdown } from '../../components/orders/AmountsBreakdown';
import { StatusBadge } from '../../components/orders/StatusBadge';
import { Alert } from '../../components/ui/Alert';
import { Spinner } from '../../components/ui/Spinner';
import { useDateTime, useMoney } from '../../lib/useMoney';
import { useOrder } from './useOrders';
import { VendorOrderCard } from './VendorOrderCard';

/** Full order view shared by the order detail and the confirmation page; amounts use the order's rate (§5). */
export function OrderView({ order, header }: { order: OrderDetail; header?: ReactNode }) {
  const { t } = useTranslation();
  const money = useMoney(order.usdToDopRate);
  const date = useDateTime();
  const a = order.shippingAddress;
  return (
    <div className="mx-auto max-w-5xl space-y-4">
      {header}
      <section className="grid gap-4 rounded-lg bg-white p-4 shadow-sm md:grid-cols-3">
        <div className="text-sm">
          <h2 className="mb-1 font-semibold">{t('orders.shipTo')}</h2>
          <address className="not-italic text-navy-700">
            {a.fullName}<br />{a.line1}{a.line2 && <>, {a.line2}</>}<br />{a.city}, {a.province} {a.postalCode}<br />{a.phone}
          </address>
        </div>
        <div className="space-y-1 text-sm">
          <h2 className="mb-1 font-semibold">{t('orders.payment')}</h2>
          <p>
            {t(`checkout.method_${order.paymentMethod}`)}
            {order.cardLast4 && <> · {order.cardBrand} •••• {order.cardLast4}</>}
          </p>
          <StatusBadge status={order.paymentStatus} kind="payment" />
          {order.couponCode && <p className="text-green-700">{t('checkout.couponApplied', { code: order.couponCode })}</p>}
        </div>
        <div>
          <h2 className="mb-1 text-sm font-semibold">{t('checkout.summary')}</h2>
          <AmountsBreakdown amounts={order.amounts} format={money} totalLabel={t('amounts.orderTotal')} />
        </div>
      </section>
      <p className="flex flex-wrap items-center gap-2 text-sm text-navy-700">
        {t('orders.number')} <strong className="text-navy-900">{order.orderNumber}</strong> · {date(order.createdAt)} ·{' '}
        <StatusBadge status={order.status} />
      </p>
      {order.vendorOrders.map((vo) => (
        <VendorOrderCard key={vo.id} orderId={order.id} vendorOrder={vo} money={money} />
      ))}
    </div>
  );
}

/** Loads an order by the `:id` route param and renders it, or 404 when it is not the customer's. */
export function OrderLoader({ render }: { render: (order: OrderDetail) => ReactNode }) {
  const { t } = useTranslation();
  const { id = '' } = useParams();
  const { data, isPending, error } = useOrder(id);
  if (isPending) return <Spinner label={t('guards.loading')} />;
  if (error) return toApiError(error).status === 404 ? <NotFoundPage /> : <Alert>{t('orders.loadError')}</Alert>;
  return render(data);
}

/** Order detail with per-vendor timelines and cancel (`/orders/:id`). */
export function OrderDetailPage() {
  const { t } = useTranslation();
  return (
    <OrderLoader
      render={(order) => (
        <OrderView
          order={order}
          header={
            <div className="flex items-baseline justify-between">
              <h1 className="text-2xl font-semibold">{t('orders.detailTitle')}</h1>
              <Link to="/orders" className="text-sm text-sky-700 hover:underline">{t('orders.back')}</Link>
            </div>
          }
        />
      )}
    />
  );
}
