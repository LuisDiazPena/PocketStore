import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import type { ProductDetail, ReviewEligibility } from '../../../api/types';
import { StarRating } from '../../../components/catalog/StarRating';
import { Alert } from '../../../components/ui/Alert';
import { Pagination } from '../../../components/ui/Pagination';
import { Spinner } from '../../../components/ui/Spinner';
import { useDateTime } from '../../../lib/useMoney';
import { hasRole, useAuthStore } from '../../../stores/authStore';
import { useProductReviews, useReviewEligibility } from './hooks';
import { ReviewForm } from './ReviewForm';

/** Translation key explaining why a signed-in customer cannot write a review. */
function blockedKey(eligibility: ReviewEligibility): string {
  if (eligibility.existingReviewStatus) return `reviews.existing_${eligibility.existingReviewStatus}`;
  return 'reviews.notVerified';
}

function WriteReview({ product }: { product: ProductDetail }) {
  const { t } = useTranslation();
  const status = useAuthStore((s) => s.status);
  const isCustomer = useAuthStore((s) => hasRole(s.user, 'Customer'));
  const eligibility = useReviewEligibility(product.id);

  if (status !== 'authenticated') {
    return (
      <p className="text-sm text-navy-700">
        <Link to={`/login?returnTo=${encodeURIComponent(`/p/${product.slug}`)}`} className="font-medium text-sky-700 underline">
          {t('reviews.signInLink')}
        </Link>{' '}
        {t('reviews.signInText')}
      </p>
    );
  }
  if (!isCustomer) return null;
  if (eligibility.isPending) return <Spinner label={t('guards.loading')} />;
  if (eligibility.isError) return <Alert>{t('reviews.loadError')}</Alert>;
  if (eligibility.data.canReview) return <ReviewForm productId={product.id} />;
  return <Alert tone="info">{t(blockedKey(eligibility.data))}</Alert>;
}

/** PDP reviews: rating summary, the verified-buyer form and approved reviews, newest first. */
export function ProductReviews({ product }: { product: ProductDetail }) {
  const { t, i18n } = useTranslation();
  const oneDecimal = new Intl.NumberFormat(i18n.language, { minimumFractionDigits: 1, maximumFractionDigits: 1 });
  const date = useDateTime();
  const [page, setPage] = useState(1);
  const { data, isPending, isError } = useProductReviews(product.id, page);

  return (
    <section aria-labelledby="pdp-reviews" className="space-y-4 rounded-lg bg-white p-4 shadow-sm">
      <div>
        <h2 id="pdp-reviews" className="text-lg font-semibold">{t('product.reviews')}</h2>
        <div className="mt-1 flex items-center gap-2 text-sm">
          <StarRating rating={product.averageRating} count={product.reviewCount} size="md" />
          {product.reviewCount > 0 && (
            <span>{t('reviews.summary', { rating: oneDecimal.format(product.averageRating), count: product.reviewCount })}</span>
          )}
        </div>
      </div>
      <WriteReview product={product} />
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('reviews.loadError')}</Alert>}
      <ul className="space-y-4">
        {data?.items.map((r) => (
          <li key={r.id} className="border-t border-navy-700/10 pt-3">
            <p className="text-sm font-medium">{r.authorName}</p>
            <p className="flex flex-wrap items-center gap-2">
              <StarRating rating={r.rating} />
              <strong className="text-sm">{r.title}</strong>
            </p>
            <p className="text-xs text-navy-700/70">{t('reviews.verified')} · {date(r.createdAt)}</p>
            <p className="mt-1 whitespace-pre-line text-sm">{r.body}</p>
          </li>
        ))}
      </ul>
      {data && <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={setPage} />}
    </section>
  );
}
