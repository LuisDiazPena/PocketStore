// Non-sensitive flag: it only tells the SPA whether a startup refresh is worth trying,
// so guests do not spend the 5/min auth rate limit on every page load (D-053).
const KEY = 'ps_session_hint';

/** Session hint helpers (no token or user data is stored). */
export const sessionHint = {
  get: (): boolean => localStorage.getItem(KEY) === '1',
  set: (): void => localStorage.setItem(KEY, '1'),
  clear: (): void => localStorage.removeItem(KEY),
};
