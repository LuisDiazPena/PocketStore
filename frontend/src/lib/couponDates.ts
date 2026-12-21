const DAY_MS = 86_400_000;

/**
 * Converts the first valid day (`YYYY-MM-DD`) to the API's inclusive UTC start.
 * @param day - Date input value.
 * @returns ISO timestamp at 00:00 UTC of that day.
 */
export function startOfDayUtc(day: string): string {
  return new Date(`${day}T00:00:00Z`).toISOString();
}

/**
 * Converts the last valid day (`YYYY-MM-DD`, inclusive) to the API's exclusive UTC expiry (D-024).
 * @param day - Date input value.
 * @returns ISO timestamp at 00:00 UTC of the following day.
 */
export function exclusiveExpiryUtc(day: string): string {
  return new Date(new Date(`${day}T00:00:00Z`).getTime() + DAY_MS).toISOString();
}

/**
 * Date input value for a UTC start.
 * @param iso - API timestamp.
 * @returns `YYYY-MM-DD` of the UTC day.
 */
export function toStartDay(iso: string): string {
  return new Date(iso).toISOString().slice(0, 10);
}

/**
 * Date input value (last valid day) for an exclusive UTC expiry.
 * @param iso - API timestamp.
 * @returns `YYYY-MM-DD` of the last instant before the expiry.
 */
export function toLastDay(iso: string): string {
  return new Date(new Date(iso).getTime() - 1).toISOString().slice(0, 10);
}
