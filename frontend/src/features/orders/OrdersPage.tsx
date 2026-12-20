import { useTranslation } from 'react-i18next';
import { Link, useSearchParams } from 'react-router';
import type { OrderSummary } from '../../api/types';
import { StatusBadge } from '../../components/orders/StatusBadge';
import { Alert } from '../../components/ui/Alert';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { useDateTime, useMoney } from '../../lib/useMoney';
import { useMyOrders } from './useOrders';

function OrderRow({ order }: { order: OrderSummary }) {
  const { t } = useTranslation();
  const money = useMoney(order.usdToDopRate);
  const date = useDateTime();
  return (
    <li className="rounded-lg bg-white shadow-sm">
      <div className="flex flex-wrap gap-x-8 gap-y-1 rounded-t-lg bg-surface px-4 py-2 text-xs text-navy-700">
        <span>{t('orders.placed')}<br /><strong className="text-sm text-navy-900">{date(order.createdAt)}</strong></span>
        <span>{t('amounts.total')}<br /><strong className="text-sm text-navy-900">{money(order.grandTotal)}</strong></span>
        <span className="ml-auto text-right">{t('orders.number')}<br /><strong className="text-sm text-navy-900">{order.orderNumber}</strong></span>
      </div>
      <div className="flex flex-wrap items-center justify-between gap-3 px-4 py-3">
        <div className="flex items-center gap-2">
          <StatusBadge status={order.status} />
          <StatusBadge status={order.paymentStatus} kind="payment" />
          <span className="text-sm text-navy-700">{t('orders.items', { count: order.itemCount })}</span>
        </div>
        <Link to={`/orders/${order.id}`} className="text-sm font-medium text-sky-700 hover:underline">
          {t('orders.viewDetail')}
        </Link>
      </div>
    </li>
  );
}

/** "My orders": paginated history with status and totals (§1). */
export function OrdersPage() {
  const { t } = useTranslation();
  const [query, setQuery] = useSearchParams();
  const page = Math.max(1, Number(query.get('page')) || 1);
  const { data, isPending, isError } = useMyOrders(page);
  return (
    <section className="mx-auto max-w-4xl space-y-4">
      <h1 className="text-2xl font-semibold">{t('orders.title')}</h1>
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('orders.loadError')}</Alert>}
      {data?.items.length === 0 && (
        <p className="rounded-lg bg-white p-8 text-center shadow-sm">
          {t('orders.empty')} <Link to="/" className="text-sky-700 hover:underline">{t('checkout.keepShopping')}</Link>
        </p>
      )}
      <ul className="space-y-4">
        {data?.items.map((o) => <OrderRow key={o.id} order={o} />)}
      </ul>
      {data && (
        <Pagination page={data.page} pageSize={data.pageSize} total={data.total}
          onChange={(p) => setQuery(p > 1 ? { page: String(p) } : {})} />
      )}
    </section>
  );
}
