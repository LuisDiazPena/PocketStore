import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { catalogApi } from '../../api/endpoints/catalog';
import type { ProductSearchParams } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { toApiQuery } from '../../lib/searchParams';

/** Category tree, cached for 10 minutes. */
export function useCategories() {
  return useQuery({ queryKey: queryKeys.categories, queryFn: catalogApi.categories, staleTime: 600_000 });
}

/** Public store settings (tax, USD rate, shipping), cached for 10 minutes. */
export function usePublicSettings() {
  return useQuery({ queryKey: queryKeys.publicSettings, queryFn: catalogApi.publicSettings, staleTime: 600_000 });
}

/**
 * Product search; keeps the previous page on screen while the next one loads.
 * @param params - Normalized search parameters.
 */
export function useProductSearch(params: ProductSearchParams) {
  return useQuery({
    queryKey: queryKeys.search(toApiQuery(params).toString()),
    queryFn: () => catalogApi.search(params),
    placeholderData: keepPreviousData,
  });
}

/**
 * Product detail by slug.
 * @param slug - Product slug from the route.
 */
export function useProduct(slug: string) {
  return useQuery({ queryKey: queryKeys.product(slug), queryFn: () => catalogApi.product(slug), enabled: slug.length > 0 });
}
