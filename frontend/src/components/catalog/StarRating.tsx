import { Star } from 'lucide-react';
import { useTranslation } from 'react-i18next';

/** Props of {@link StarRating}. */
export interface StarRatingProps {
  /** Average or single rating from 0 to 5. */
  rating: number;
  /** Number of approved reviews; omitted for a single review. */
  count?: number;
  size?: 'sm' | 'md';
}

/**
 * Five stars filled to the nearest half with an accessible text equivalent.
 * Shows "No reviews yet" when `count` is 0.
 */
export function StarRating({ rating, count, size = 'sm' }: StarRatingProps) {
  const { t, i18n } = useTranslation();
  if (count === 0) return <span className="text-xs text-navy-700/70">{t('product.noReviews')}</span>;
  const rounded = Math.round(rating * 2) / 2;
  const formatted = new Intl.NumberFormat(i18n.language, { maximumFractionDigits: 1 }).format(rating);
  const icon = size === 'md' ? 'size-5' : 'size-4';
  return (
    <span className="inline-flex items-center gap-1">
      <span role="img" aria-label={t('reviews.starsLabel', { rating: formatted })} className="inline-flex">
        {[1, 2, 3, 4, 5].map((n) => (
          <span key={n} className={`relative ${icon}`} aria-hidden="true">
            <Star className={`absolute inset-0 ${icon} text-accent-500`} />
            {/* Half stars clip a filled icon over the outline instead of shipping another asset. */}
            {rounded >= n - 0.5 && (
              <span className={`absolute inset-y-0 left-0 overflow-hidden ${rounded >= n ? 'w-full' : 'w-1/2'}`}>
                <Star className={`${icon} max-w-none fill-accent-500 text-accent-500`} />
              </span>
            )}
          </span>
        ))}
      </span>
      {count !== undefined && <span className="text-xs text-sky-700">({count})</span>}
    </span>
  );
}
