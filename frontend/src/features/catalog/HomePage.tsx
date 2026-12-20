import { Truck } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import type { ProductSearchParams } from '../../api/types';
import { ProductCard } from '../../components/catalog/ProductCard';
import { Spinner } from '../../components/ui/Spinner';
import { useMoney } from '../../lib/useMoney';
import { useCategories, useProductSearch, usePublicSettings } from './hooks';

const GRID_BASE: ProductSearchParams = { brands: [], vendorIds: [], inStock: true, sort: 'newest', page: 1, pageSize: 8 };

function ProductGrid({ title, params, moreTo }: { title: string; params: ProductSearchParams; moreTo: string }) {
  const { t } = useTranslation();
  const { data, isPending } = useProductSearch(params);
  const headingId = `home-${params.sort}`;
  return (
    <section aria-labelledby={headingId}>
      <div className="mb-3 flex items-baseline justify-between">
        <h2 id={headingId} className="text-xl font-semibold">{title}</h2>
        <Link to={moreTo} className="text-sm text-sky-700 hover:underline">{t('home.seeMore')}</Link>
      </div>
      {isPending ? (
        <Spinner label={t('guards.loading')} />
      ) : (
        <ul className="grid grid-cols-2 gap-3 md:grid-cols-4">
          {(data?.items ?? []).map((p) => (
            <li key={p.id}>
              <ProductCard product={p} />
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}

/** Landing page: hero, category grid and two deal grids (§11 phase 6). */
export function HomePage() {
  const { t } = useTranslation();
  const money = useMoney();
  const { data: categories = [] } = useCategories();
  const threshold = usePublicSettings().data?.freeShippingThreshold;
  return (
    <div className="space-y-8">
      <section className="rounded-lg bg-linear-to-r from-navy-800 to-navy-700 p-8 text-white shadow-sm">
        <h1 className="text-3xl font-bold">{t('home.title')}</h1>
        <p className="mt-2 text-white/80">{t('home.subtitle')}</p>
        {threshold !== undefined && (
          <p className="mt-4 inline-flex items-center gap-2 rounded-full bg-accent-400 px-4 py-1.5 text-sm font-semibold text-navy-950">
            <Truck className="size-4" aria-hidden="true" />
            {t('home.freeShipping', { amount: money(threshold) })}
          </p>
        )}
      </section>
      <section aria-labelledby="home-categories">
        <h2 id="home-categories" className="mb-3 text-xl font-semibold">{t('home.shopNow')}</h2>
        <ul className="grid gap-4 sm:grid-cols-3">
          {categories.map((c) => (
            <li key={c.id} className="rounded-lg bg-white p-5 shadow-sm">
              <Link to={`/search?categoryId=${c.id}`} className="text-lg font-semibold hover:text-accent-600">
                {c.name}
              </Link>
              <ul className="mt-2 space-y-1 text-sm">
                {c.children.map((child) => (
                  <li key={child.id}>
                    <Link to={`/search?categoryId=${child.id}`} className="text-sky-700 hover:underline">
                      {child.name}
                    </Link>
                  </li>
                ))}
              </ul>
            </li>
          ))}
        </ul>
      </section>
      <ProductGrid title={t('home.newArrivals')} params={GRID_BASE} moreTo="/search?sort=newest&inStock=true" />
      <ProductGrid
        title={t('home.deals')}
        params={{ ...GRID_BASE, sort: 'price_asc' }}
        moreTo="/search?sort=price_asc&inStock=true"
      />
    </div>
  );
}
