import { useCallback } from 'react';
import { usePublicSettings } from '../features/catalog/hooks';
import { usePreferencesStore } from '../stores/preferencesStore';
import { formatCurrency, formatMoney } from './money';

/**
 * Formats DOP amounts in the selected currency and language.
 * Until the USD rate loads, amounts are shown in DOP rather than with a guessed rate.
 * @param snapshotRate - Rate stored on an order; past orders keep the rate they were placed with (§5).
 * @returns A formatter taking an amount in DOP.
 */
export function useMoney(snapshotRate?: number): (amountDop: number) => string {
  const { currency, language } = usePreferencesStore();
  const publicRate = usePublicSettings().data?.usdToDopRate;
  const rate = snapshotRate ?? publicRate;
  return useCallback(
    (amountDop: number) =>
      rate ? formatMoney(amountDop, currency, rate, language) : formatCurrency(amountDop, 'DOP', language),
    [currency, language, rate],
  );
}

/**
 * Formats ISO timestamps in the UI language.
 * @returns A formatter producing a medium date with a short time.
 */
export function useDateTime(): (iso: string) => string {
  const language = usePreferencesStore((s) => s.language);
  return useCallback(
    (iso: string) =>
      new Intl.DateTimeFormat(language === 'es' ? 'es-DO' : 'en-US', { dateStyle: 'medium', timeStyle: 'short' }).format(
        new Date(iso),
      ),
    [language],
  );
}

/**
 * Formats amounts in DOP regardless of the selected currency; panels edit and report the store's base currency.
 * @returns A formatter taking an amount in DOP.
 */
export function useDop(): (amountDop: number) => string {
  const language = usePreferencesStore((s) => s.language);
  return useCallback((amountDop: number) => formatCurrency(amountDop, 'DOP', language), [language]);
}
