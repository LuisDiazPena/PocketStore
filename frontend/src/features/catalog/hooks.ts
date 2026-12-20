import { useQuery } from '@tanstack/react-query';
import { catalogApi } from '../../api/endpoints/catalog';
import { queryKeys } from '../../app/queryClient';

/** Category tree, cached for 10 minutes. */
export function useCategories() {
  return useQuery({ queryKey: queryKeys.categories, queryFn: catalogApi.categories, staleTime: 600_000 });
}

/** Public store settings (tax, USD rate, shipping), cached for 10 minutes. */
export function usePublicSettings() {
  return useQuery({ queryKey: queryKeys.publicSettings, queryFn: catalogApi.publicSettings, staleTime: 600_000 });
}
