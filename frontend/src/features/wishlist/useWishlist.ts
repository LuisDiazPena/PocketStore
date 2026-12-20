import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { wishlistApi } from '../../api/endpoints/shopping';
import { queryKeys } from '../../app/queryClient';
import { hasRole, useAuthStore } from '../../stores/authStore';

/** The customer's wishlist; disabled for everyone else. */
export function useWishlist() {
  const enabled = useAuthStore((s) => hasRole(s.user, 'Customer'));
  return useQuery({ queryKey: queryKeys.wishlist, queryFn: wishlistApi.list, enabled });
}

/** Add/remove mutations that refresh the wishlist afterwards. */
export function useWishlistMutations() {
  const client = useQueryClient();
  const onSuccess = () => client.invalidateQueries({ queryKey: queryKeys.wishlist });
  return {
    add: useMutation({ mutationFn: wishlistApi.add, onSuccess }),
    remove: useMutation({ mutationFn: wishlistApi.remove, onSuccess }),
  };
}
