import { api } from '../client';
import type { Cart, GuestCartItemRequest } from '../types';

/** Customer cart endpoints (`/api/cart`). */
export const cartApi = {
  get: async () => (await api.get<Cart>('/cart')).data,
  add: async (variantId: string, quantity: number) => (await api.post<Cart>('/cart/items', { variantId, quantity })).data,
  merge: async (items: GuestCartItemRequest[]) => (await api.post<Cart>('/cart/merge', { items })).data,
  setQuantity: async (variantId: string, quantity: number) =>
    (await api.put<Cart>(`/cart/items/${encodeURIComponent(variantId)}`, { quantity })).data,
  remove: async (variantId: string) => (await api.delete<Cart>(`/cart/items/${encodeURIComponent(variantId)}`)).data,
};
