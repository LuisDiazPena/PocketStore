import { refreshSession } from '../../api/client';
import { authApi } from '../../api/endpoints/auth';
import { cartApi } from '../../api/endpoints/cart';
import type { AuthResponse } from '../../api/types';
import { queryClient, queryKeys } from '../../app/queryClient';
import { toMergeItems } from '../../lib/guestCart';
import { sessionHint } from '../../lib/sessionHint';
import { hasRole, useAuthStore } from '../../stores/authStore';
import { useGuestCartStore } from '../../stores/guestCartStore';

function dropUserQueries(): void {
  queryClient.removeQueries({ queryKey: queryKeys.cart });
  queryClient.removeQueries({ queryKey: queryKeys.addresses });
  queryClient.removeQueries({ queryKey: queryKeys.wishlist });
  queryClient.removeQueries({ queryKey: queryKeys.ordersRoot });
}

/**
 * Stores a new session and merges the guest cart into the customer's server cart (§9).
 * The guest cart is cleared only after the merge succeeds, so nothing is lost on errors.
 * @param response - Login/register response.
 */
export async function startSession(response: AuthResponse): Promise<void> {
  useAuthStore.getState().setSession(response.accessToken, response.user);
  sessionHint.set();
  dropUserQueries();

  const { lines, clear } = useGuestCartStore.getState();
  if (!hasRole(response.user, 'Customer') || lines.length === 0) return;
  try {
    const cart = await cartApi.merge(toMergeItems(lines));
    clear();
    queryClient.setQueryData(queryKeys.cart, cart);
  } catch {
    // Keep the guest lines; the next sign-in retries the merge.
  }
}

/** Revokes the refresh token family, then drops all user data held in memory. */
export async function endSession(): Promise<void> {
  try {
    await authApi.logout();
  } finally {
    useAuthStore.getState().clearSession();
    sessionHint.clear();
    dropUserQueries();
  }
}

/**
 * Restores the session from the refresh cookie on startup when a previous sign-in left the hint.
 * Always resolves the auth status to `authenticated` or `anonymous` so route guards can decide.
 */
export async function restoreSession(): Promise<void> {
  if (!sessionHint.get()) {
    useAuthStore.getState().clearSession();
    return;
  }
  await refreshSession().catch(() => undefined);
}
