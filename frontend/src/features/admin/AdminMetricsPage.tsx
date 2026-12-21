import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { PanelCard, StatTile } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Spinner } from '../../components/ui/Spinner';
import { useDateTime, useDop } from '../../lib/useMoney';
import { StatusCountTable } from '../../components/panel/StatusCountTable';
import { useAdminMetrics } from './hooks';
import { VendorActions } from './VendorActions';

/** Admin metrics as plain numbers and tables (scope cut D-068): GMV, orders by status, top products, pending vendors. */
export function AdminMetricsPage() {
  const { t } = useTranslation();
  const money = useDop();
  const date = useDateTime();
  const { data, isPending, isError } = useAdminMetrics();
  if (isPending) return <Spinner label={t('guards.loading')} />;
  if (isError) return <Alert>{t('panel.loadError')}</Alert>;
  return (
    <div className="space-y-4">
      <div className="grid gap-3 sm:grid-cols-3">
        <StatTile label={t('admin.gmv')} value={money(data.gmv)} />
        <StatTile label={t('admin.orderCount')} value={data.orderCount} />
        <StatTile label={t('admin.pendingVendors')} value={data.pendingVendors.length} />
      </div>
      <div className="grid gap-4 lg:grid-cols-2">
        <PanelCard title={t('panel.ordersByStatus')}><StatusCountTable rows={data.ordersByStatus} /></PanelCard>
        <PanelCard title={t('admin.topProducts')}>
          {data.topProducts.length === 0 ? (
            <p className="text-sm text-navy-700">{t('panel.noData')}</p>
          ) : (
            <table className="w-full text-sm">
              <thead><tr className="text-left text-navy-700"><th className="py-1">{t('vendor.product')}</th><th className="py-1 text-right">{t('admin.units')}</th><th className="py-1 text-right">{t('admin.revenue')}</th></tr></thead>
              <tbody>
                {data.topProducts.map((p) => (
                  <tr key={p.productId} className="border-t border-navy-700/10">
                    <td className="py-1">{p.productName}</td>
                    <td className="py-1 text-right tabular-nums">{p.unitsSold}</td>
                    <td className="py-1 text-right tabular-nums">{money(p.revenue)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </PanelCard>
      </div>
      <PanelCard title={t('admin.pendingVendors')} actions={<Link to="/admin/vendors?status=Pending" className="text-sm text-sky-700 hover:underline">{t('admin.allVendors')}</Link>}>
        {data.pendingVendors.length === 0 ? (
          <p className="text-sm text-navy-700">{t('admin.noPendingVendors')}</p>
        ) : (
          <ul>
            {data.pendingVendors.map((v) => (
              <li key={v.id} className="flex flex-wrap items-center justify-between gap-2 border-t border-navy-700/10 py-2 text-sm">
                <span><strong>{v.storeName}</strong> · {v.ownerEmail} · {date(v.createdAt)}</span>
                <VendorActions vendor={v} />
              </li>
            ))}
          </ul>
        )}
      </PanelCard>
    </div>
  );
}
