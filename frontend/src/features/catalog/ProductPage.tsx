import { Store } from 'lucide-react';
import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link, useParams } from 'react-router';
import { toApiError } from '../../api/errors';
import type { ProductDetail } from '../../api/types';
import { NotFoundPage } from '../../app/StaticPages';
import { Alert } from '../../components/ui/Alert';
import { Spinner } from '../../components/ui/Spinner';
import { BuyBox } from './BuyBox';
import { useProduct } from './hooks';
import { ProductGallery } from './ProductGallery';

function defaultVariantId(product: ProductDetail): string | undefined {
  return (product.variants.find((v) => v.isActive && v.stock > 0) ?? product.variants.find((v) => v.isActive) ?? product.variants[0])?.id;
}

function ProductView({ product }: { product: ProductDetail }) {
  const { t } = useTranslation();
  const [variantId, setVariantId] = useState(() => defaultVariantId(product));
  const variant = product.variants.find((v) => v.id === variantId);

  return (
    <article className="space-y-6">
      <nav aria-label={t('product.breadcrumb')} className="text-sm">
        <ol className="flex flex-wrap gap-1 text-sky-700">
          {product.breadcrumb.map((c, i) => (
            <li key={c.id}>
              {i > 0 && <span aria-hidden="true" className="mx-1 text-navy-700">›</span>}
              <Link to={`/search?categoryId=${c.id}`} className="hover:underline">{c.name}</Link>
            </li>
          ))}
        </ol>
      </nav>
      <div className="grid gap-6 lg:grid-cols-[1fr_1fr_18rem]">
        <ProductGallery images={product.images} productName={product.name} />
        <div className="space-y-4">
          <div>
            <h1 className="text-2xl font-semibold">{product.name}</h1>
            <p className="text-sm text-navy-700">
              {t('product.brand')}: {product.brand} ·{' '}
              <span>{t('product.soldBy', { vendor: product.vendor.storeName })}</span>
            </p>
            <p className="mt-1 text-sm text-navy-700/70">{t('product.noReviews')}</p>
          </div>
          <fieldset>
            <legend className="mb-2 text-sm font-semibold">{t('product.variant')}: {variant?.label}</legend>
            <div className="flex flex-wrap gap-2">
              {product.variants.map((v) => {
                const unavailable = !v.isActive || v.stock === 0;
                return (
                  <label key={v.id} className={`cursor-pointer rounded-md border px-3 py-1.5 text-sm has-[:checked]:border-accent-500 has-[:checked]:ring-2 has-[:checked]:ring-accent-300 has-[:focus-visible]:outline-2 has-[:focus-visible]:outline-accent-500 ${unavailable ? 'border-dashed border-navy-700/30 text-navy-700/60' : 'border-navy-700/30'}`}>
                    <input type="radio" name="variant" value={v.id} checked={v.id === variantId} onChange={() => setVariantId(v.id)} className="sr-only" />
                    {v.label}
                  </label>
                );
              })}
            </div>
          </fieldset>
          <section aria-labelledby="pdp-about">
            <h2 id="pdp-about" className="font-semibold">{t('product.about')}</h2>
            <p className="mt-1 whitespace-pre-line text-sm leading-relaxed">{product.description}</p>
          </section>
        </div>
        <BuyBox key={variant?.id} product={product} variant={variant} />
      </div>
      {product.specifications.length > 0 && (
        <section aria-labelledby="pdp-specs" className="rounded-lg bg-white p-4 shadow-sm">
          <h2 id="pdp-specs" className="mb-2 text-lg font-semibold">{t('product.specifications')}</h2>
          <table className="w-full max-w-2xl text-sm">
            <tbody>
              {product.specifications.map((s) => (
                <tr key={s.key} className="border-b border-navy-700/10 last:border-0">
                  <th scope="row" className="w-1/3 bg-surface px-3 py-2 text-left font-medium">{s.key}</th>
                  <td className="px-3 py-2">{s.value}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      )}
      <section aria-labelledby="pdp-vendor" className="flex gap-4 rounded-lg bg-white p-4 shadow-sm">
        {product.vendor.logoUrl ? (
          <img src={product.vendor.logoUrl} alt="" referrerPolicy="no-referrer" className="size-16 rounded object-cover" />
        ) : (
          <Store className="size-16 text-navy-700/40" aria-hidden="true" />
        )}
        <div>
          <h2 id="pdp-vendor" className="font-semibold">{product.vendor.storeName}</h2>
          <p className="text-sm text-navy-700">{product.vendor.description}</p>
          <Link to={`/search?vendor=${product.vendor.id}`} className="text-sm text-sky-700 hover:underline">
            {t('product.vendorProducts')}
          </Link>
        </div>
      </section>
      <section aria-labelledby="pdp-reviews" className="rounded-lg bg-white p-4 shadow-sm">
        <h2 id="pdp-reviews" className="text-lg font-semibold">{t('product.reviews')}</h2>
        <p className="mt-1 text-sm text-navy-700">{t('product.noReviews')}</p>
      </section>
    </article>
  );
}

/** Product detail page (`/p/:slug`). */
export function ProductPage() {
  const { t } = useTranslation();
  const { slug = '' } = useParams();
  const { data, isPending, error } = useProduct(slug);
  if (isPending) return <Spinner label={t('guards.loading')} />;
  if (error) return toApiError(error).status === 404 ? <NotFoundPage /> : <Alert>{t('product.loadError')}</Alert>;
  return <ProductView key={data.id} product={data} />;
}
