import type { Currency, Language } from '../api/types';

const LOCALES: Record<Language, string> = { es: 'es-DO', en: 'en-US' };

// Intl renders DOP as "DOP" in en-US and USD as "US$" in es-DO; the spec fixes RD$ and $ (§1).
const SYMBOLS: Record<Currency, string> = { DOP: 'RD$', USD: '$' };

/**
 * Converts a DOP amount to the display currency.
 * @param amountDop - Amount in the base currency (DOP).
 * @param currency - Target currency.
 * @param usdToDopRate - Public settings rate (DOP per USD).
 * @returns The converted amount (display only; checkout totals come from the server).
 */
export function convertFromDop(amountDop: number, currency: Currency, usdToDopRate: number): number {
  if (currency === 'DOP') return amountDop;
  if (!(usdToDopRate > 0)) throw new RangeError('usdToDopRate must be positive');
  return amountDop / usdToDopRate;
}

/**
 * Formats an amount already expressed in `currency`.
 * @param amount - Amount in the target currency.
 * @param currency - Currency code.
 * @param language - UI language selecting the locale.
 * @returns For example `RD$1,250.00` or `$19.84`.
 */
export function formatCurrency(amount: number, currency: Currency, language: Language): string {
  const formatter = new Intl.NumberFormat(LOCALES[language], {
    style: 'currency',
    currency,
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
  return formatter
    .formatToParts(amount)
    .map((part) => (part.type === 'currency' ? SYMBOLS[currency] : part.value))
    .join('')
    .replace(/\s+(?=\d)/u, '');
}

/**
 * Converts a DOP amount and formats it for display.
 * @param amountDop - Amount in DOP.
 * @param currency - Display currency.
 * @param usdToDopRate - Public settings rate.
 * @param language - UI language.
 * @returns The formatted string.
 */
export function formatMoney(amountDop: number, currency: Currency, usdToDopRate: number, language: Language): string {
  return formatCurrency(convertFromDop(amountDop, currency, usdToDopRate), currency, language);
}
