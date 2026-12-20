import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { checkoutApi } from '../../api/endpoints/shopping';
import { toApiError } from '../../api/errors';
import type { Cart, Currency, OrderDetail, PlaceOrderRequest, QuoteRequest } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { newIdempotencyKey } from '../../lib/idempotency';

const quoteKey = (request: QuoteRequest, cart: Cart | undefined) =>
  ['checkout', 'quote', request, cart?.items.map((i) => `${i.variantId}:${i.quantity}`).join(',')] as const;

/**
 * Server quote for the current cart, address, coupon and currency; recomputed whenever any of them changes.
 * @param request - Quote input; disabled until an address is chosen.
 * @param cart - Current server cart (part of the cache key).
 */
export function useQuote(request: QuoteRequest | null, cart: Cart | undefined) {
  return useQuery({
    queryKey: request ? quoteKey(request, cart) : ['checkout', 'quote', 'idle'],
    queryFn: () => checkoutApi.quote(request as QuoteRequest),
    enabled: request !== null && (cart?.items.length ?? 0) > 0,
    staleTime: 0,
  });
}

/**
 * Validates a coupon by requesting a quote with it, caching the result for {@link useQuote}.
 * @returns A function resolving to the API error info, or null when the coupon applies.
 */
export function useCouponCheck() {
  const client = useQueryClient();
  return async (addressId: string, couponCode: string, currency: Currency, cart: Cart | undefined) => {
    const request: QuoteRequest = { addressId, couponCode, currency };
    try {
      await client.fetchQuery({ queryKey: quoteKey(request, cart), queryFn: () => checkoutApi.quote(request), staleTime: 0 });
      return null;
    } catch (error) {
      return toApiError(error);
    }
  };
}

/**
 * Places the order with one `Idempotency-Key` per attempt (§5). The key is kept after network failures,
 * so a retry cannot create a second order, and renewed once the server has answered with an error.
 * @param onPlaced - Called with the created (or replayed) order.
 */
export function usePlaceOrder(onPlaced: (order: OrderDetail) => void) {
  const client = useQueryClient();
  const [key, setKey] = useState(newIdempotencyKey);
  return useMutation({
    mutationFn: (body: PlaceOrderRequest) => checkoutApi.placeOrder(body, key),
    onSuccess: (order) => {
      client.setQueryData(queryKeys.order(order.id), order);
      // Navigate before emptying the cart so checkout never flashes its "empty cart" state.
      onPlaced(order);
      client.setQueryData(queryKeys.cart, { items: [], itemCount: 0, subtotal: 0 } satisfies Cart);
      void client.invalidateQueries({ queryKey: queryKeys.ordersRoot });
      void client.invalidateQueries({ queryKey: ['products'] });
    },
    onError: (error) => {
      if (toApiError(error).status !== null) setKey(newIdempotencyKey());
      if (toApiError(error).status === 409) void client.invalidateQueries({ queryKey: queryKeys.cart });
    },
  });
}
