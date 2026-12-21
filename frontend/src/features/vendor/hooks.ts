import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { vendorApi } from '../../api/endpoints/vendor';
import type { VendorOrderStatus, VendorProduct } from '../../api/types';

/** Rows per page in vendor lists. */
export const VENDOR_PAGE_SIZE = 20;

/** Query keys of the vendor panel. */
export const vendorKeys = {
  root: ['vendor'] as const,
  dashboard: ['vendor', 'dashboard'] as const,
  products: (page: number) => ['vendor', 'products', page] as const,
  product: (id: string) => ['vendor', 'product', id] as const,
  orders: (status: string, page: number) => ['vendor', 'orders', status, page] as const,
};

/** Dashboard figures of the caller's store. */
export function useVendorDashboard() {
  return useQuery({ queryKey: vendorKeys.dashboard, queryFn: vendorApi.dashboard });
}

/**
 * A page of the caller's products.
 * @param page - 1-based page.
 */
export function useVendorProducts(page: number) {
  return useQuery({
    queryKey: vendorKeys.products(page),
    queryFn: () => vendorApi.products(page, VENDOR_PAGE_SIZE),
    placeholderData: keepPreviousData,
  });
}

/**
 * One of the caller's products; another vendor's product is 404 (§6).
 * @param id - Product id.
 */
export function useVendorProduct(id: string) {
  return useQuery({ queryKey: vendorKeys.product(id), queryFn: () => vendorApi.product(id), enabled: id.length > 0 });
}

/**
 * A product mutation that refreshes the product, the vendor lists and the public catalog afterwards.
 * @param productId - Product being edited.
 * @param mutationFn - The API call; may return the updated product to cache it directly.
 */
export function useProductMutation<TArgs, TResult>(productId: string, mutationFn: (args: TArgs) => Promise<TResult>) {
  const client = useQueryClient();
  return useMutation({
    mutationFn,
    onSuccess: async (result) => {
      if (isVendorProduct(result)) client.setQueryData(vendorKeys.product(productId), result);
      await Promise.all([
        client.invalidateQueries({ queryKey: vendorKeys.root }),
        client.invalidateQueries({ queryKey: ['products'] }),
      ]);
    },
  });
}

function isVendorProduct(value: unknown): value is VendorProduct {
  return typeof value === 'object' && value !== null && 'variants' in value && 'images' in value;
}

/**
 * A page of the caller's sub-orders, optionally filtered by status.
 * @param status - Status filter or undefined for all.
 * @param page - 1-based page.
 */
export function useVendorOrders(status: VendorOrderStatus | undefined, page: number) {
  return useQuery({
    queryKey: vendorKeys.orders(status ?? 'all', page),
    queryFn: () => vendorApi.orders(status, page, VENDOR_PAGE_SIZE),
    placeholderData: keepPreviousData,
  });
}

/** Moves a sub-order to a new status; refreshes vendor data and customer order caches. */
export function useChangeVendorOrderStatus() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, status, note }: { id: string; status: VendorOrderStatus; note: string | null }) =>
      vendorApi.changeOrderStatus(id, status, note),
    onSuccess: async () => {
      await Promise.all([
        client.invalidateQueries({ queryKey: vendorKeys.root }),
        client.invalidateQueries({ queryKey: ['products'] }),
      ]);
    },
  });
}
