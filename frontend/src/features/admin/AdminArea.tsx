import { BarChart3, FolderTree, MessageSquareText, Settings, Store, TicketPercent } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Route, Routes } from 'react-router';
import { NotFoundPage } from '../../app/StaticPages';
import { PanelShell } from '../../components/panel/PanelShell';
import { AdminCategoriesPage } from './AdminCategoriesPage';
import { AdminCouponsPage } from './AdminCouponsPage';
import { AdminMetricsPage } from './AdminMetricsPage';
import { AdminReviewsPage } from './AdminReviewsPage';
import { AdminSettingsPage } from './AdminSettingsPage';
import { AdminVendorsPage } from './AdminVendorsPage';

/** Admin panel (lazy chunk): metrics, vendors, categories, coupons, review moderation and store settings. */
export function AdminArea() {
  const { t } = useTranslation();
  const icon = 'size-4';
  return (
    <Routes>
      <Route
        element={
          <PanelShell
            title={t('panel.adminTitle')}
            navLabel={t('panel.sections')}
            tabs={[
              { to: '/admin', end: true, label: t('admin.metricsTitle'), icon: <BarChart3 className={icon} aria-hidden="true" /> },
              { to: '/admin/vendors', label: t('admin.vendorsTitle'), icon: <Store className={icon} aria-hidden="true" /> },
              { to: '/admin/categories', label: t('admin.categoriesTitle'), icon: <FolderTree className={icon} aria-hidden="true" /> },
              { to: '/admin/coupons', label: t('admin.couponsTitle'), icon: <TicketPercent className={icon} aria-hidden="true" /> },
              { to: '/admin/reviews', label: t('admin.reviewsTitle'), icon: <MessageSquareText className={icon} aria-hidden="true" /> },
              { to: '/admin/settings', label: t('admin.settingsTitle'), icon: <Settings className={icon} aria-hidden="true" /> },
            ]}
          />
        }
      >
        <Route index element={<AdminMetricsPage />} />
        <Route path="vendors" element={<AdminVendorsPage />} />
        <Route path="categories" element={<AdminCategoriesPage />} />
        <Route path="coupons" element={<AdminCouponsPage />} />
        <Route path="reviews" element={<AdminReviewsPage />} />
        <Route path="settings" element={<AdminSettingsPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}
