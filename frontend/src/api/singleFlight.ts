/**
 * Wraps an async function so concurrent callers share one in-flight call.
 * Used for token refresh: every request that got a 401 waits on the same refresh (§9).
 * @param fn - The function to deduplicate.
 * @returns A function returning the shared promise while a call is pending.
 */
export function singleFlight<T>(fn: () => Promise<T>): () => Promise<T> {
  let inFlight: Promise<T> | null = null;
  return () => {
    inFlight ??= fn().finally(() => {
      inFlight = null;
    });
    return inFlight;
  };
}
