import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ordersApi } from '../../api/endpoints/shopping';
import type { VendorOrderStatus } from '../../api/types';
import { queryKeys } from '../../app/queryClient';

/** Orders per page in "My orders". */
export const ORDERS_PAGE_SIZE = 10;

/** Statuses from which a customer may cancel a sub-order (§5). */
export const CUSTOMER_CANCELLABLE: readonly VendorOrderStatus[] = ['Pending', 'Paid'];

/**
 * A page of the customer's orders, newest first.
 * @param page - 1-based page.
 */
export function useMyOrders(page: number) {
  return useQuery({
    queryKey: queryKeys.orders(page),
    queryFn: () => ordersApi.mine(page, ORDERS_PAGE_SIZE),
    placeholderData: keepPreviousData,
  });
}

/**
 * One of the customer's orders; other users' orders are 404 (§6).
 * @param id - Order id.
 */
export function useOrder(id: string) {
  return useQuery({ queryKey: queryKeys.order(id), queryFn: () => ordersApi.get(id), enabled: id.length > 0 });
}

/** Cancels a sub-order; the response replaces the cached order and the list is refreshed. */
export function useCancelVendorOrder() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ orderId, vendorOrderId }: { orderId: string; vendorOrderId: string }) => ordersApi.cancel(orderId, vendorOrderId),
    onSuccess: (order) => {
      client.setQueryData(queryKeys.order(order.id), order);
      void client.invalidateQueries({ queryKey: ['orders', 'mine'] });
      void client.invalidateQueries({ queryKey: ['products'] });
    },
  });
}
