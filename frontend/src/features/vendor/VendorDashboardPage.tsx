import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { PanelCard, StatTile } from '../../components/panel/PanelShell';
import { StatusCountTable } from '../../components/panel/StatusCountTable';
import { Alert } from '../../components/ui/Alert';
import { Spinner } from '../../components/ui/Spinner';
import { useDop } from '../../lib/useMoney';
import { useVendorDashboard } from './hooks';

/** Vendor dashboard: product counts, low stock, revenue and sub-orders per status. */
export function VendorDashboardPage() {
  const { t } = useTranslation();
  const money = useDop();
  const { data, isPending, isError } = useVendorDashboard();
  if (isPending) return <Spinner label={t('guards.loading')} />;
  if (isError) return <Alert>{t('panel.loadError')}</Alert>;
  return (
    <div className="space-y-4">
      <p className="text-navy-700">{data.storeName}</p>
      <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
        <StatTile label={t('vendor.revenue')} value={money(data.revenue)} />
        <StatTile label={t('vendor.products')} value={data.productCount} />
        <StatTile label={t('vendor.activeProducts')} value={data.activeProductCount} />
        <StatTile label={t('vendor.lowStock')} value={data.lowStockVariantCount} />
      </div>
      <PanelCard title={t('panel.ordersByStatus')} actions={<Link to="/vendor/orders" className="text-sm text-sky-700 hover:underline">{t('vendor.viewOrders')}</Link>}>
        <StatusCountTable rows={data.ordersByStatus} />
      </PanelCard>
    </div>
  );
}
