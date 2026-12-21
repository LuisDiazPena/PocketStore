import { useTranslation } from 'react-i18next';
import { useSearchParams } from 'react-router';
import type { VendorStatus } from '../../api/types';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { useDateTime } from '../../lib/useMoney';
import { useAdminVendors } from './hooks';
import { VendorActions } from './VendorActions';

const STATUSES: VendorStatus[] = ['Pending', 'Approved', 'Suspended', 'Rejected'];

/** Vendor list with a status filter and approve / suspend / reject actions. */
export function AdminVendorsPage() {
  const { t } = useTranslation();
  const date = useDateTime();
  const [query, setQuery] = useSearchParams();
  const status = STATUSES.find((s) => s === query.get('status'));
  const page = Math.max(1, Number(query.get('page')) || 1);
  const { data, isPending, isError } = useAdminVendors(status, page);

  const update = (next: { status?: string; page?: number }) => {
    const params: Record<string, string> = {};
    const s = next.status ?? status;
    if (s) params.status = s;
    if (next.page && next.page > 1) params.page = String(next.page);
    setQuery(params);
  };

  return (
    <PanelCard
      title={t('admin.vendorsTitle')}
      actions={
        <label className="flex items-center gap-2 text-sm">
          {t('panel.status')}
          <select value={status ?? ''} onChange={(e) => update({ status: e.target.value })} className="rounded-md border border-navy-700/30 bg-white px-2 py-1">
            <option value="">{t('panel.all')}</option>
            {STATUSES.map((s) => <option key={s} value={s}>{t(`admin.vendorStatus_${s}`)}</option>)}
          </select>
        </label>
      }
    >
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('panel.loadError')}</Alert>}
      {data?.items.length === 0 && <p className="py-6 text-center text-navy-700">{t('panel.noData')}</p>}
      <ul>
        {data?.items.map((v) => (
          <li key={v.id} className="flex flex-wrap items-center justify-between gap-3 border-t border-navy-700/10 py-3 text-sm">
            <div className="min-w-0">
              <p><strong>{v.storeName}</strong> <span className="ml-2 rounded bg-surface px-1.5 py-0.5 text-xs">{t(`admin.vendorStatus_${v.status}`)}</span></p>
              <p className="text-navy-700">{v.ownerEmail} · {t('admin.appliedAt', { date: date(v.createdAt) })}</p>
              <p className="max-w-prose truncate text-navy-700">{v.description}</p>
            </div>
            <VendorActions vendor={v} />
          </li>
        ))}
      </ul>
      {data && <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={(p) => update({ page: p })} />}
    </PanelCard>
  );
}
