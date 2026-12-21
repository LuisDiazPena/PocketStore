import { keepPreviousData, useMutation, useQuery, useQueryClient, type QueryKey } from '@tanstack/react-query';
import { adminApi } from '../../api/endpoints/admin';
import type { VendorStatus } from '../../api/types';

/** Rows per page in admin lists. */
export const ADMIN_PAGE_SIZE = 20;

/** Query keys of the admin panel. */
export const adminKeys = {
  root: ['admin'] as const,
  metrics: ['admin', 'metrics'] as const,
  vendors: (status: string, page: number) => ['admin', 'vendors', status, page] as const,
  coupons: (page: number) => ['admin', 'coupons', page] as const,
  reviews: (status: string, page: number) => ['admin', 'reviews', status, page] as const,
  settings: ['admin', 'settings'] as const,
};

/** Store metrics: GMV, orders by status, top products, pending vendors. */
export function useAdminMetrics() {
  return useQuery({ queryKey: adminKeys.metrics, queryFn: adminApi.metrics });
}

/**
 * A page of vendors, optionally filtered by status.
 * @param status - Status filter or undefined for all.
 * @param page - 1-based page.
 */
export function useAdminVendors(status: VendorStatus | undefined, page: number) {
  return useQuery({
    queryKey: adminKeys.vendors(status ?? 'all', page),
    queryFn: () => adminApi.vendors(status, page, ADMIN_PAGE_SIZE),
    placeholderData: keepPreviousData,
  });
}

/**
 * A page of coupons.
 * @param page - 1-based page.
 */
export function useAdminCoupons(page: number) {
  return useQuery({ queryKey: adminKeys.coupons(page), queryFn: () => adminApi.coupons(page, ADMIN_PAGE_SIZE), placeholderData: keepPreviousData });
}

/** Current store settings. */
export function useAdminSettings() {
  return useQuery({ queryKey: adminKeys.settings, queryFn: adminApi.settings });
}

/**
 * An admin mutation that invalidates the admin caches plus any extra keys afterwards.
 * @param mutationFn - The API call.
 * @param extraKeys - Other caches the change affects (catalog, public settings…).
 */
export function useAdminMutation<TArgs, TResult>(mutationFn: (args: TArgs) => Promise<TResult>, extraKeys: QueryKey[] = []) {
  const client = useQueryClient();
  return useMutation({
    mutationFn,
    onSuccess: async () => {
      await Promise.all([adminKeys.root, ...extraKeys].map((queryKey) => client.invalidateQueries({ queryKey })));
    },
  });
}
