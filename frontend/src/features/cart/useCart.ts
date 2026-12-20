import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { cartApi } from '../../api/endpoints/cart';
import type { Cart } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { hasRole, useAuthStore } from '../../stores/authStore';
import { useGuestCartStore } from '../../stores/guestCartStore';

/**
 * Whether the current visitor shops with the server cart (signed-in customer) or the guest cart.
 * @returns `server`, `guest`, or `none` for admins/vendors, who do not shop (D-044).
 */
export function useCartMode(): 'server' | 'guest' | 'none' {
  const { status, user } = useAuthStore();
  if (status !== 'authenticated') return 'guest';
  return hasRole(user, 'Customer') ? 'server' : 'none';
}

/** The signed-in customer's server cart; disabled for guests. */
export function useServerCart() {
  const enabled = useCartMode() === 'server';
  return useQuery({ queryKey: queryKeys.cart, queryFn: cartApi.get, enabled });
}

/** Number of units in the active cart, for the header badge. */
export function useCartCount(): number {
  const mode = useCartMode();
  const serverCount = useServerCart().data?.itemCount ?? 0;
  const guestCount = useGuestCartStore((s) => s.lines.reduce((sum, l) => sum + l.quantity, 0));
  if (mode === 'server') return serverCount;
  return mode === 'guest' ? guestCount : 0;
}

/** Server cart mutations that replace the cached cart with the response. */
export function useServerCartMutations() {
  const client = useQueryClient();
  const onSuccess = (cart: Cart) => client.setQueryData(queryKeys.cart, cart);
  return {
    setQuantity: useMutation({
      mutationFn: ({ variantId, quantity }: { variantId: string; quantity: number }) =>
        cartApi.setQuantity(variantId, quantity),
      onSuccess,
    }),
    remove: useMutation({ mutationFn: (variantId: string) => cartApi.remove(variantId), onSuccess }),
  };
}
