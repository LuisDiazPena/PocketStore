import type { ReactNode } from 'react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import type { ProductSummary } from '../../api/types';
import { useMoney } from '../../lib/useMoney';
import { ProductImage } from './ProductImage';
import { StarRating } from './StarRating';

/** Props of {@link ProductCard}. */
export interface ProductCardProps {
  product: ProductSummary;
  action?: ReactNode;
}

/** Search/wishlist card: image, name, vendor, "from" price, availability and the star rating. */
export function ProductCard({ product, action }: ProductCardProps) {
  const { t } = useTranslation();
  const money = useMoney();
  return (
    <article className="flex h-full flex-col rounded-lg bg-white p-3 shadow-sm transition hover:shadow-md">
      <Link to={`/p/${product.slug}`} className="group flex flex-1 flex-col">
        <ProductImage src={product.mainImageUrl} alt={product.name} className="aspect-square w-full rounded" />
        <h3 className="mt-3 line-clamp-2 font-medium group-hover:text-accent-600">{product.name}</h3>
        <p className="text-xs text-navy-700">
          {product.brand} · {t('product.soldBy', { vendor: product.vendorName })}
        </p>
        <p className="mt-1"><StarRating rating={product.averageRating} count={product.reviewCount} /></p>
        <p className="mt-auto pt-2">
          <span className="text-xs text-navy-700">{t('product.from')} </span>
          <span className="text-lg font-semibold">{money(product.minPrice)}</span>
        </p>
        {!product.inStock && <p className="text-sm font-medium text-red-700">{t('product.outOfStock')}</p>}
      </Link>
      {action && <div className="mt-2">{action}</div>}
    </article>
  );
}
