import { api } from '../client';
import type { OrderDetail, OrderSummary, PagedResult, PlaceOrderRequest, ProductSummary, Quote, QuoteRequest } from '../types';

/** Customer wishlist endpoints (`/api/wishlist`). */
export const wishlistApi = {
  list: async () => (await api.get<ProductSummary[]>('/wishlist')).data,
  add: async (productId: string) => {
    await api.post(`/wishlist/${encodeURIComponent(productId)}`);
  },
  remove: async (productId: string) => {
    await api.delete(`/wishlist/${encodeURIComponent(productId)}`);
  },
};

/** Checkout endpoints (`/api/checkout`). */
export const checkoutApi = {
  quote: async (body: QuoteRequest) => (await api.post<Quote>('/checkout/quote', body)).data,
  placeOrder: async (body: PlaceOrderRequest, idempotencyKey: string) =>
    (await api.post<OrderDetail>('/checkout/orders', body, { headers: { 'Idempotency-Key': idempotencyKey } })).data,
};

/** Customer order endpoints (`/api/orders`). */
export const ordersApi = {
  mine: async (page: number, pageSize: number) =>
    (await api.get<PagedResult<OrderSummary>>('/orders/mine', { params: { page, pageSize } })).data,
  get: async (id: string) => (await api.get<OrderDetail>(`/orders/${encodeURIComponent(id)}`)).data,
  cancel: async (orderId: string, vendorOrderId: string) =>
    (
      await api.post<OrderDetail>(
        `/orders/${encodeURIComponent(orderId)}/vendor-orders/${encodeURIComponent(vendorOrderId)}/cancel`,
      )
    ).data,
};
