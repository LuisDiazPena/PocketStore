import type { ProductSearchParams, ProductSort } from '../api/types';

/** Results per page in the search view. */
export const SEARCH_PAGE_SIZE = 12;

const SORTS: readonly ProductSort[] = ['relevance', 'price_asc', 'price_desc', 'newest', 'rating'];

/** "N stars and up" options of the rating filter (the API accepts 1–4). */
export const MIN_RATINGS: readonly number[] = [4, 3, 2, 1];
const GUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/iu;

function parseAmount(value: string | null): number | undefined {
  if (value === null || value.trim() === '') return undefined;
  const n = Number(value);
  return Number.isFinite(n) && n >= 0 ? n : undefined;
}

/**
 * Reads the search state from the URL (§9: filters live in the query string).
 * Invalid values are dropped so a hand-edited URL never produces a 400.
 * @param query - The page's URL search params.
 * @returns Normalized search parameters.
 */
export function parseSearchParams(query: URLSearchParams): ProductSearchParams {
  const sort = query.get('sort');
  const page = Number(query.get('page'));
  const categoryId = query.get('categoryId');
  const q = query.get('q')?.trim().slice(0, 100);
  let minPrice = parseAmount(query.get('minPrice'));
  let maxPrice = parseAmount(query.get('maxPrice'));
  if (minPrice !== undefined && maxPrice !== undefined && maxPrice < minPrice) [minPrice, maxPrice] = [maxPrice, minPrice];
  return {
    q: q || undefined,
    categoryId: categoryId && GUID.test(categoryId) ? categoryId : undefined,
    minPrice,
    maxPrice,
    brands: [...new Set(query.getAll('brand').filter((b) => b.length > 0 && b.length <= 100))].slice(0, 20),
    vendorIds: [...new Set(query.getAll('vendor').filter((v) => GUID.test(v)))].slice(0, 20),
    inStock: query.get('inStock') === 'true',
    minRating: MIN_RATINGS.find((r) => String(r) === query.get('minRating')),
    sort: SORTS.find((s) => s === sort) ?? 'relevance',
    page: Number.isInteger(page) && page > 0 ? page : 1,
    pageSize: SEARCH_PAGE_SIZE,
  };
}

/**
 * Writes the search state back to the URL, omitting defaults to keep links short.
 * @param params - Search parameters.
 * @returns URL search params for `/search`.
 */
export function toUrlQuery(params: ProductSearchParams): URLSearchParams {
  const query = new URLSearchParams();
  if (params.q) query.set('q', params.q);
  if (params.categoryId) query.set('categoryId', params.categoryId);
  if (params.minPrice !== undefined) query.set('minPrice', String(params.minPrice));
  if (params.maxPrice !== undefined) query.set('maxPrice', String(params.maxPrice));
  params.brands.forEach((b) => query.append('brand', b));
  params.vendorIds.forEach((v) => query.append('vendor', v));
  if (params.inStock) query.set('inStock', 'true');
  if (params.minRating !== undefined) query.set('minRating', String(params.minRating));
  if (params.sort !== 'relevance') query.set('sort', params.sort);
  if (params.page > 1) query.set('page', String(params.page));
  return query;
}

/**
 * Builds the API query; ASP.NET binds lists from repeated keys, not axios' default `brands[]`.
 * @param params - Search parameters.
 * @returns URL search params for `GET /api/products`.
 */
export function toApiQuery(params: ProductSearchParams): URLSearchParams {
  const query = new URLSearchParams();
  if (params.q) query.set('q', params.q);
  if (params.categoryId) query.set('categoryId', params.categoryId);
  if (params.minPrice !== undefined) query.set('minPrice', String(params.minPrice));
  if (params.maxPrice !== undefined) query.set('maxPrice', String(params.maxPrice));
  params.brands.forEach((b) => query.append('brands', b));
  params.vendorIds.forEach((v) => query.append('vendorIds', v));
  if (params.inStock) query.set('inStock', 'true');
  if (params.minRating !== undefined) query.set('minRating', String(params.minRating));
  query.set('sort', params.sort);
  query.set('page', String(params.page));
  query.set('pageSize', String(params.pageSize));
  return query;
}

/**
 * Toggles a value in a multi-select filter.
 * @param values - Current values.
 * @param value - Value to add or remove.
 * @returns A new array.
 */
export function toggleValue(values: readonly string[], value: string): string[] {
  return values.includes(value) ? values.filter((v) => v !== value) : [...values, value];
}
