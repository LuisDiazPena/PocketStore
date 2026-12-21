import { Hourglass, LayoutDashboard, Package, Truck } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Route, Routes } from 'react-router';
import { NotFoundPage } from '../../app/StaticPages';
import { PanelShell } from '../../components/panel/PanelShell';
import { MessagePage } from '../../components/ui/MessagePage';
import { useAuthStore } from '../../stores/authStore';
import { ProductEditorPage } from './ProductEditorPage';
import { VendorDashboardPage } from './VendorDashboardPage';
import { VendorOrdersPage } from './VendorOrdersPage';
import { VendorProductsPage } from './VendorProductsPage';

/** Vendor panel (lazy chunk): non-approved vendors see the pending-approval page (§9), approved ones the panel. */
export function VendorArea() {
  const { t } = useTranslation();
  const status = useAuthStore((s) => s.user?.vendorStatus) ?? 'Pending';
  if (status !== 'Approved') {
    return (
      <MessagePage
        icon={<Hourglass className="size-10" aria-hidden="true" />}
        title={t('guards.pendingTitle')}
        text={t('guards.pendingText', { status: t(`guards.status_${status}`) })}
        action={{ to: '/', label: t('guards.goHome') }}
      />
    );
  }
  const icon = 'size-4';
  return (
    <Routes>
      <Route
        element={
          <PanelShell
            title={t('panel.vendorTitle')}
            navLabel={t('panel.sections')}
            tabs={[
              { to: '/vendor', end: true, label: t('vendor.dashboard'), icon: <LayoutDashboard className={icon} aria-hidden="true" /> },
              { to: '/vendor/products', label: t('vendor.productsTitle'), icon: <Package className={icon} aria-hidden="true" /> },
              { to: '/vendor/orders', label: t('vendor.ordersTitle'), icon: <Truck className={icon} aria-hidden="true" /> },
            ]}
          />
        }
      >
        <Route index element={<VendorDashboardPage />} />
        <Route path="products" element={<VendorProductsPage />} />
        <Route path="products/:id" element={<ProductEditorPage />} />
        <Route path="orders" element={<VendorOrdersPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}
