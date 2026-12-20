/**
 * Creates an `Idempotency-Key` (D-036: 8–64 chars of `[A-Za-z0-9_-]`).
 * One key is kept per checkout attempt so a retried submit returns the same order (§5).
 * @returns A random UUID without dashes (32 hex chars).
 */
export function newIdempotencyKey(): string {
  return crypto.randomUUID().replaceAll('-', '');
}
