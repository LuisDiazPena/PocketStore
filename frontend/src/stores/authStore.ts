import { create } from 'zustand';
import type { CurrentUser, Role } from '../api/types';

/** `unknown` until the startup refresh attempt finishes. */
export type AuthStatus = 'unknown' | 'anonymous' | 'authenticated';

/** In-memory auth state; never persisted (§6 frontend tokens). */
export interface AuthState {
  status: AuthStatus;
  accessToken: string | null;
  user: CurrentUser | null;
  setSession: (accessToken: string, user: CurrentUser) => void;
  clearSession: () => void;
}

/** Auth store holding the access token in memory only. */
export const useAuthStore = create<AuthState>()((set) => ({
  status: 'unknown',
  accessToken: null,
  user: null,
  setSession: (accessToken, user) => set({ status: 'authenticated', accessToken, user }),
  clearSession: () => set({ status: 'anonymous', accessToken: null, user: null }),
}));

/**
 * Checks whether a user has a role.
 * @param user - The user or null.
 * @param role - Role to check.
 * @returns True when the user holds the role.
 */
export function hasRole(user: CurrentUser | null, role: Role): boolean {
  return user?.roles.includes(role) ?? false;
}
