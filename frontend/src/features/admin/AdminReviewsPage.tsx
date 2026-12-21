import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { Link, useSearchParams } from 'react-router';
import { reviewsApi, type ReviewAction } from '../../api/endpoints/reviews';
import type { AdminReview, ReviewStatus } from '../../api/types';
import { StarRating } from '../../components/catalog/StarRating';
import { MutationError } from '../../components/panel/MutationError';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { useDateTime } from '../../lib/useMoney';
import { ADMIN_PAGE_SIZE, adminKeys, useAdminMutation } from './hooks';

const STATUSES: ReviewStatus[] = ['Pending', 'Approved', 'Rejected'];

/** Approve / reject buttons; only pending reviews can be moderated (the domain forbids other transitions). */
function ReviewActions({ review }: { review: AdminReview }) {
  const { t } = useTranslation();
  // Approval changes the product rating, so catalog caches and the product's reviews refresh too.
  const act = useAdminMutation(
    ({ id, action }: { id: string; action: ReviewAction }) => reviewsApi.moderate(id, action),
    [['products'], ['reviews', review.productId]],
  );
  if (review.status !== 'Pending') return null;
  const run = (action: ReviewAction) => {
    if (action === 'reject' && !window.confirm(t('admin.confirmRejectReview', { title: review.title }))) return;
    act.mutate({ id: review.id, action });
  };
  return (
    <div className="flex flex-wrap items-center justify-end gap-2">
      {(['approve', 'reject'] as const).map((action) => (
        <Button key={action} type="button" variant={action === 'approve' ? 'primary' : 'secondary'}
          isLoading={act.isPending && act.variables.action === action} onClick={() => run(action)}>
          {t(`admin.action_${action}`)}
        </Button>
      ))}
      <MutationError error={act.error} />
    </div>
  );
}

/** Review moderation queue, oldest first, filtered by status (pending by default). */
export function AdminReviewsPage() {
  const { t } = useTranslation();
  const date = useDateTime();
  const [query, setQuery] = useSearchParams();
  const raw = query.get('status');
  const status = raw === 'all' ? undefined : (STATUSES.find((s) => s === raw) ?? 'Pending');
  const page = Math.max(1, Number(query.get('page')) || 1);
  const { data, isPending, isError } = useQuery({
    queryKey: adminKeys.reviews(status ?? 'all', page),
    queryFn: () => reviewsApi.adminList(status, page, ADMIN_PAGE_SIZE),
    placeholderData: keepPreviousData,
  });

  const update = (next: { status?: string; page?: number }) => {
    const params: Record<string, string> = { status: next.status ?? status ?? 'all' };
    if (next.page && next.page > 1) params.page = String(next.page);
    setQuery(params);
  };

  return (
    <PanelCard
      title={t('admin.reviewsTitle')}
      actions={
        <label className="flex items-center gap-2 text-sm">
          {t('panel.status')}
          <select value={status ?? 'all'} onChange={(e) => update({ status: e.target.value })} className="rounded-md border border-navy-700/30 bg-white px-2 py-1">
            <option value="all">{t('panel.all')}</option>
            {STATUSES.map((s) => <option key={s} value={s}>{t(`admin.reviewStatus_${s}`)}</option>)}
          </select>
        </label>
      }
    >
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('panel.loadError')}</Alert>}
      {data?.items.length === 0 && <p className="py-6 text-center text-navy-700">{t('panel.noData')}</p>}
      <ul>
        {data?.items.map((r) => (
          <li key={r.id} className="flex flex-wrap items-start justify-between gap-3 border-t border-navy-700/10 py-3 text-sm">
            <div className="min-w-0 max-w-prose space-y-1">
              <p>
                <Link to={`/p/${r.productSlug}`} className="font-semibold text-sky-700 hover:underline">{r.productName}</Link>
                <span className="ml-2 rounded bg-surface px-1.5 py-0.5 text-xs">{t(`admin.reviewStatus_${r.status}`)}</span>
              </p>
              <p className="flex flex-wrap items-center gap-2"><StarRating rating={r.rating} /> <strong>{r.title}</strong></p>
              <p className="whitespace-pre-line">{r.body}</p>
              <p className="text-navy-700">{r.authorName} · {r.authorEmail} · {date(r.createdAt)}</p>
            </div>
            <ReviewActions review={r} />
          </li>
        ))}
      </ul>
      {data && <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={(p) => update({ page: p })} />}
    </PanelCard>
  );
}
