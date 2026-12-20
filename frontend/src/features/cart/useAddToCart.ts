import { useMutation, useQueryClient } from '@tanstack/react-query';
import { cartApi } from '../../api/endpoints/cart';
import type { ProductDetail, ProductVariant } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { useGuestCartStore } from '../../stores/guestCartStore';
import { useCartMode } from './useCart';

/** Input of {@link useAddToCart}. */
export interface AddToCartInput {
  product: ProductDetail;
  variant: ProductVariant;
  quantity: number;
}

/**
 * Adds a variant to the server cart (customers) or the guest cart with a display snapshot (D-055).
 * @returns A mutation; it rejects for admins and vendors, who do not shop (D-056).
 */
export function useAddToCart() {
  const client = useQueryClient();
  const mode = useCartMode();
  const addGuest = useGuestCartStore((s) => s.add);
  return useMutation({
    mutationFn: async ({ product, variant, quantity }: AddToCartInput) => {
      if (mode === 'server') {
        client.setQueryData(queryKeys.cart, await cartApi.add(variant.id, quantity));
        return;
      }
      if (mode === 'none') throw new Error('This account cannot shop.');
      const image = product.images.find((i) => i.isMain) ?? product.images[0];
      addGuest({
        variantId: variant.id,
        quantity,
        snapshot: {
          productSlug: product.slug,
          productName: product.name,
          variantLabel: variant.label,
          imageUrl: image?.url ?? null,
          vendorName: product.vendor.storeName,
          unitPrice: variant.price,
        },
      });
    },
  });
}
