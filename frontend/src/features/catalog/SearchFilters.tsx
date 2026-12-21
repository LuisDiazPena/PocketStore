import { useState, type FormEvent } from 'react';
import { useTranslation } from 'react-i18next';
import type { ProductSearchParams, SearchFacets } from '../../api/types';
import { Button } from '../../components/ui/Button';
import { StarRating } from '../../components/catalog/StarRating';
import { MIN_RATINGS, toggleValue } from '../../lib/searchParams';
import { usePreferencesStore } from '../../stores/preferencesStore';
import { usePublicSettings } from './hooks';

/** Props of {@link SearchFilters}. */
export interface SearchFiltersProps {
  params: ProductSearchParams;
  facets: SearchFacets | undefined;
  onChange: (next: ProductSearchParams) => void;
}

const round2 = (n: number) => Math.round(n * 100) / 100;

function FacetGroup({ legend, options, selected, onToggle }: {
  legend: string;
  options: { value: string; label: string; count: number }[];
  selected: string[];
  onToggle: (value: string) => void;
}) {
  if (options.length === 0) return null;
  return (
    <fieldset>
      <legend className="mb-1 font-semibold">{legend}</legend>
      <ul className="space-y-1">
        {options.map((o) => (
          <li key={o.value}>
            <label className="flex items-center gap-2">
              <input type="checkbox" checked={selected.includes(o.value)} onChange={() => onToggle(o.value)} className="accent-accent-500" />
              <span>{o.label}</span>
              <span className="text-navy-700/60">({o.count})</span>
            </label>
          </li>
        ))}
      </ul>
    </fieldset>
  );
}

/**
 * Sidebar filters: price range, availability, rating, brand and vendor (§1). Prices are typed in the display
 * currency but stored in the URL in DOP, the API's currency.
 */
export function SearchFilters({ params, facets, onChange }: SearchFiltersProps) {
  const { t } = useTranslation();
  const currency = usePreferencesStore((s) => s.currency);
  const rate = usePublicSettings().data?.usdToDopRate;
  const factor = currency === 'USD' && rate ? rate : 1;
  const shown = (dop: number | undefined) => (dop === undefined ? '' : String(round2(dop / factor)));
  const [min, setMin] = useState(shown(params.minPrice));
  const [max, setMax] = useState(shown(params.maxPrice));

  const applyPrice = (event: FormEvent) => {
    event.preventDefault();
    const toDop = (v: string) => (v.trim() === '' || !(Number(v) >= 0) ? undefined : round2(Number(v) * factor));
    onChange({ ...params, minPrice: toDop(min), maxPrice: toDop(max), page: 1 });
  };

  return (
    <aside className="space-y-5 text-sm" aria-label={t('search.filters')}>
      <form onSubmit={applyPrice}>
        <fieldset>
          <legend className="mb-1 font-semibold">{t('search.price', { currency })}</legend>
          <div className="flex items-center gap-2">
            <label className="sr-only" htmlFor="price-min">{t('search.minPrice')}</label>
            <input id="price-min" type="number" min={0} step="0.01" inputMode="decimal" value={min}
              placeholder={t('search.minPrice')} onChange={(e) => setMin(e.target.value)}
              className="w-24 rounded-md border border-navy-700/30 px-2 py-1" />
            <span aria-hidden="true">–</span>
            <label className="sr-only" htmlFor="price-max">{t('search.maxPrice')}</label>
            <input id="price-max" type="number" min={0} step="0.01" inputMode="decimal" value={max}
              placeholder={t('search.maxPrice')} onChange={(e) => setMax(e.target.value)}
              className="w-24 rounded-md border border-navy-700/30 px-2 py-1" />
            <Button type="submit" variant="secondary" className="px-3 py-1">{t('search.go')}</Button>
          </div>
        </fieldset>
      </form>
      <label className="flex items-center gap-2">
        <input type="checkbox" checked={params.inStock} className="accent-accent-500"
          onChange={(e) => onChange({ ...params, inStock: e.target.checked, page: 1 })} />
        <span className="font-semibold">{t('search.inStockOnly')}</span>
      </label>
      <fieldset>
        <legend className="mb-1 font-semibold">{t('search.rating')}</legend>
        <ul className="space-y-1">
          {[undefined, ...MIN_RATINGS].map((r) => (
            <li key={r ?? 'any'}>
              <label className="flex items-center gap-2">
                <input type="radio" name="min-rating" checked={params.minRating === r} className="accent-accent-500"
                  onChange={() => onChange({ ...params, minRating: r, page: 1 })} />
                {r === undefined ? <span>{t('search.anyRating')}</span> : (
                  <>
                    <StarRating rating={r} />
                    <span>{t('search.andUp')}</span>
                  </>
                )}
              </label>
            </li>
          ))}
        </ul>
      </fieldset>
      <FacetGroup legend={t('search.brand')} options={facets?.brands ?? []} selected={params.brands}
        onToggle={(v) => onChange({ ...params, brands: toggleValue(params.brands, v), page: 1 })} />
      <FacetGroup legend={t('search.vendor')} options={facets?.vendors ?? []} selected={params.vendorIds}
        onToggle={(v) => onChange({ ...params, vendorIds: toggleValue(params.vendorIds, v), page: 1 })} />
    </aside>
  );
}
