import { describe, expect, it } from 'vitest';
import { newIdempotencyKey } from './idempotency';
import { parseSearchParams, SEARCH_PAGE_SIZE, toApiQuery, toggleValue, toUrlQuery } from './searchParams';

const CATEGORY = '0190f5a2-1111-7aaa-8bbb-123456789abc';

describe('parseSearchParams', () => {
  it('returns defaults for an empty query', () => {
    expect(parseSearchParams(new URLSearchParams())).toEqual({
      q: undefined,
      categoryId: undefined,
      minPrice: undefined,
      maxPrice: undefined,
      brands: [],
      vendorIds: [],
      inStock: false,
      sort: 'relevance',
      page: 1,
      pageSize: SEARCH_PAGE_SIZE,
    });
  });

  it('drops invalid values instead of sending them to the API', () => {
    const p = parseSearchParams(
      new URLSearchParams('categoryId=nope&sort=bogus&minRating=5&page=-2&minPrice=abc&vendor=x&brand=&inStock=1'),
    );
    expect(p).toMatchObject({ categoryId: undefined, sort: 'relevance', minRating: undefined, page: 1, minPrice: undefined, vendorIds: [], brands: [], inStock: false });
  });

  it('swaps an inverted price range and dedupes brands', () => {
    const p = parseSearchParams(new URLSearchParams('minPrice=500&maxPrice=100&brand=Acme&brand=Acme'));
    expect(p).toMatchObject({ minPrice: 100, maxPrice: 500, brands: ['Acme'] });
  });

  it('round-trips through the URL', () => {
    const query = `q=phone&categoryId=${CATEGORY}&minPrice=10&brand=A&brand=B&vendor=${CATEGORY}&inStock=true&sort=price_asc&page=3`;
    const parsed = parseSearchParams(new URLSearchParams(query));
    expect(parseSearchParams(toUrlQuery(parsed))).toEqual(parsed);
  });

  it('keeps the rating filter and sort through the URL and the API query', () => {
    const parsed = parseSearchParams(new URLSearchParams('minRating=4&sort=rating'));
    expect(parsed).toMatchObject({ minRating: 4, sort: 'rating' });
    expect(toUrlQuery(parsed).toString()).toBe('minRating=4&sort=rating');
    expect(toApiQuery(parsed).get('minRating')).toBe('4');
    expect(toApiQuery(parseSearchParams(new URLSearchParams())).has('minRating')).toBe(false);
  });
});

describe('toApiQuery', () => {
  it('repeats list keys the way ASP.NET binds them', () => {
    const p = parseSearchParams(new URLSearchParams(`brand=A&brand=B&vendor=${CATEGORY}`));
    const query = toApiQuery(p);
    expect(query.getAll('brands')).toEqual(['A', 'B']);
    expect(query.getAll('vendorIds')).toEqual([CATEGORY]);
    expect(query.get('pageSize')).toBe(String(SEARCH_PAGE_SIZE));
    expect(query.has('inStock')).toBe(false);
  });
});

describe('toggleValue', () => {
  it('adds and removes', () => {
    expect(toggleValue(['a'], 'b')).toEqual(['a', 'b']);
    expect(toggleValue(['a', 'b'], 'a')).toEqual(['b']);
  });
});

describe('newIdempotencyKey', () => {
  it('matches the API format and is unique', () => {
    const a = newIdempotencyKey();
    expect(a).toMatch(/^[A-Za-z0-9_-]{8,64}$/u);
    expect(newIdempotencyKey()).not.toBe(a);
  });
});
