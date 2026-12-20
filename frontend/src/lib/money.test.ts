import { describe, expect, it } from 'vitest';
import { convertFromDop, formatCurrency, formatMoney } from './money';

describe('money', () => {
  it('keeps DOP amounts unchanged', () => {
    expect(convertFromDop(1250, 'DOP', 63)).toBe(1250);
  });

  it('converts DOP to USD with the public rate', () => {
    expect(convertFromDop(630, 'USD', 63)).toBe(10);
  });

  it('rejects a non-positive rate for USD', () => {
    expect(() => convertFromDop(10, 'USD', 0)).toThrow(RangeError);
  });

  it.each([
    ['es', 'DOP', 'RD$1,250.50'],
    ['en', 'DOP', 'RD$1,250.50'],
    ['en', 'USD', '$1,250.50'],
    ['es', 'USD', '$1,250.50'],
  ] as const)('formats %s/%s with the fixed symbol', (language, currency, expected) => {
    expect(formatCurrency(1250.5, currency, language)).toBe(expected);
  });

  it('formats a converted amount with two decimals', () => {
    expect(formatMoney(1000, 'USD', 63, 'en')).toBe('$15.87');
  });
});
