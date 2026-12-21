import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useSearchParams } from 'react-router';
import type { VendorOrderStatus, VendorPanelOrder } from '../../api/types';
import { StatusBadge } from '../../components/orders/StatusBadge';
import { MutationError } from '../../components/panel/MutationError';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { useDateTime, useDop } from '../../lib/useMoney';
import { vendorNextStatuses } from '../../lib/vendorOrderActions';
import { useChangeVendorOrderStatus, useVendorOrders } from './hooks';

const STATUSES: VendorOrderStatus[] = ['Pending', 'Paid', 'Preparing', 'Shipped', 'Delivered', 'Cancelled'];

function OrderCard({ order }: { order: VendorPanelOrder }) {
  const { t } = useTranslation();
  const money = useDop();
  const date = useDateTime();
  const [note, setNote] = useState('');
  const change = useChangeVendorOrderStatus();
  const next = vendorNextStatuses(order.status, order.paymentMethod);
  const a = order.shippingAddress;

  const move = (status: VendorOrderStatus) => {
    if (status === 'Cancelled' && !window.confirm(t('vendor.cancelConfirm', { number: order.orderNumber }))) return;
    change.mutate({ id: order.id, status, note: note.trim() || null }, { onSuccess: () => setNote('') });
  };

  return (
    <li className="rounded-lg border border-navy-700/15">
      <div className="flex flex-wrap items-center gap-x-6 gap-y-1 rounded-t-lg bg-surface px-4 py-2 text-xs text-navy-700">
        <span>{t('orders.number')} <strong className="text-sm text-navy-900">{order.orderNumber}</strong></span>
        <span>{date(order.createdAt)}</span>
        <span>{t(`checkout.method_${order.paymentMethod}`)}</span>
        <span className="ml-auto"><StatusBadge status={order.status} /></span>
      </div>
      <div className="grid gap-4 p-4 md:grid-cols-3">
        <ul className="space-y-1 text-sm md:col-span-2">
          {order.items.map((i) => (
            <li key={i.id} className="flex justify-between gap-2">
              <span>{i.quantity} × {i.productName} {i.variantLabel && <span className="text-navy-700">({i.variantLabel})</span>} <span className="font-mono text-xs text-navy-700">{i.sku}</span></span>
              <span className="tabular-nums">{money(i.lineTotal)}</span>
            </li>
          ))}
          <li className="flex justify-between border-t border-navy-700/10 pt-1 font-semibold">
            <span>{t('amounts.vendorTotal')}</span><span className="tabular-nums">{money(order.amounts.total)}</span>
          </li>
        </ul>
        <address className="text-sm not-italic">
          <strong>{t('orders.shipTo')}</strong><br />
          {a.fullName}<br />{a.line1}{a.line2 && `, ${a.line2}`}<br />{a.city}, {a.province} {a.postalCode}<br />{a.phone}
        </address>
      </div>
      {next.length > 0 && (
        <div className="flex flex-wrap items-end gap-2 border-t border-navy-700/10 px-4 py-3">
          <label className="flex-1 text-sm">
            <span className="mb-1 block font-semibold">{t('vendor.note')}</span>
            <input value={note} maxLength={500} onChange={(e) => setNote(e.target.value)}
              className="w-full rounded-md border border-navy-700/30 px-3 py-2 text-sm" />
          </label>
          {next.map((s) => (
            <Button key={s} type="button" variant={s === 'Cancelled' ? 'secondary' : 'primary'} isLoading={change.isPending && change.variables.status === s} onClick={() => move(s)}>
              {t(`vendor.moveTo_${s}`)}
            </Button>
          ))}
        </div>
      )}
      {order.status === 'Pending' && order.paymentMethod === 'MockCard' && (
        <p className="px-4 pb-3 text-xs text-navy-700">{t('vendor.awaitingPayment')}</p>
      )}
      <div className="px-4 pb-3"><MutationError error={change.error} /></div>
    </li>
  );
}

/** The caller's sub-orders with a status filter and the allowed status actions (§5, D-007). */
export function VendorOrdersPage() {
  const { t } = useTranslation();
  const [query, setQuery] = useSearchParams();
  const raw = query.get('status');
  const status = STATUSES.find((s) => s === raw);
  const page = Math.max(1, Number(query.get('page')) || 1);
  const { data, isPending, isError } = useVendorOrders(status, page);

  const update = (next: { status?: string; page?: number }) => {
    const params: Record<string, string> = {};
    const s = next.status ?? status;
    if (s) params.status = s;
    if (next.page && next.page > 1) params.page = String(next.page);
    setQuery(params);
  };

  return (
    <PanelCard
      title={t('vendor.ordersTitle')}
      actions={
        <label className="flex items-center gap-2 text-sm">
          {t('panel.status')}
          <select value={status ?? ''} onChange={(e) => update({ status: e.target.value })} className="rounded-md border border-navy-700/30 bg-white px-2 py-1">
            <option value="">{t('panel.all')}</option>
            {STATUSES.map((s) => <option key={s} value={s}>{t(`status.${s}`)}</option>)}
          </select>
        </label>
      }
    >
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('panel.loadError')}</Alert>}
      {data?.items.length === 0 && <p className="py-6 text-center text-navy-700">{t('vendor.noOrders')}</p>}
      <ul className="space-y-4">{data?.items.map((o) => <OrderCard key={o.id} order={o} />)}</ul>
      {data && <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={(p) => update({ page: p })} />}
    </PanelCard>
  );
}
