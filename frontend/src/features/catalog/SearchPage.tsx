import { useTranslation } from 'react-i18next';
import { useSearchParams } from 'react-router';
import type { CategoryNode, ProductSearchParams, ProductSort } from '../../api/types';
import { ProductCard } from '../../components/catalog/ProductCard';
import { Alert } from '../../components/ui/Alert';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { parseSearchParams, toUrlQuery } from '../../lib/searchParams';
import { useCategories, useProductSearch } from './hooks';
import { SearchFilters } from './SearchFilters';

const SORTS: ProductSort[] = ['relevance', 'price_asc', 'price_desc', 'newest', 'rating'];

function findCategory(nodes: CategoryNode[], id: string | undefined): CategoryNode | undefined {
  if (!id) return undefined;
  for (const node of nodes) {
    if (node.id === id) return node;
    const child = findCategory(node.children, id);
    if (child) return child;
  }
  return undefined;
}

/** Results page: sidebar filters, sort and pagination, all kept in the URL (§9). */
export function SearchPage() {
  const { t } = useTranslation();
  const [query, setQuery] = useSearchParams();
  const params = parseSearchParams(query);
  const { data, isPending, isError, isPlaceholderData } = useProductSearch(params);
  const category = findCategory(useCategories().data ?? [], params.categoryId);

  const update = (next: ProductSearchParams) => {
    setQuery(toUrlQuery(next));
    window.scrollTo({ top: 0 });
  };

  return (
    <div className="grid gap-6 md:grid-cols-[14rem_1fr]">
      {/* Remount on URL change so the price inputs reflect links like the home "see more". */}
      <SearchFilters key={query.toString()} params={params} facets={data?.facets} onChange={update} />
      <section aria-labelledby="results-title" aria-busy={isPlaceholderData}>
        <div className="mb-4 flex flex-wrap items-center justify-between gap-3 rounded-lg bg-white px-4 py-3 shadow-sm">
          <h1 id="results-title" className="text-sm">
            {data && t('search.results', { count: data.total })}
            {params.q && <> {t('search.for')} <strong>“{params.q}”</strong></>}
            {category && <> {t('search.in')} <strong>{category.name}</strong></>}
          </h1>
          <label className="flex items-center gap-2 text-sm">
            <span>{t('search.sortBy')}</span>
            <select value={params.sort} onChange={(e) => update({ ...params, sort: e.target.value as ProductSort, page: 1 })}
              className="rounded-md border border-navy-700/30 bg-surface px-2 py-1">
              {SORTS.map((s) => (
                <option key={s} value={s}>{t(`search.sort_${s}`)}</option>
              ))}
            </select>
          </label>
        </div>
        {isPending && <Spinner label={t('guards.loading')} />}
        {isError && <Alert>{t('search.error')}</Alert>}
        {data && data.items.length === 0 && <p className="rounded-lg bg-white p-8 text-center shadow-sm">{t('search.empty')}</p>}
        {data && data.items.length > 0 && (
          <>
            <ul className={`grid grid-cols-2 gap-3 lg:grid-cols-3 xl:grid-cols-4 ${isPlaceholderData ? 'opacity-60' : ''}`}>
              {data.items.map((p) => (
                <li key={p.id}>
                  <ProductCard product={p} />
                </li>
              ))}
            </ul>
            <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={(page) => update({ ...params, page })} />
          </>
        )}
      </section>
    </div>
  );
}
