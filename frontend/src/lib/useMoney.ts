import { useCallback } from 'react';
import { usePublicSettings } from '../features/catalog/hooks';
import { usePreferencesStore } from '../stores/preferencesStore';
import { formatCurrency, formatMoney } from './money';

/**
 * Formats DOP amounts in the selected currency and language.
 * Until the USD rate loads, amounts are shown in DOP rather than with a guessed rate.
 * @returns A formatter taking an amount in DOP.
 */
export function useMoney(): (amountDop: number) => string {
  const { currency, language } = usePreferencesStore();
  const rate = usePublicSettings().data?.usdToDopRate;
  return useCallback(
    (amountDop: number) =>
      rate ? formatMoney(amountDop, currency, rate, language) : formatCurrency(amountDop, 'DOP', language),
    [currency, language, rate],
  );
}
