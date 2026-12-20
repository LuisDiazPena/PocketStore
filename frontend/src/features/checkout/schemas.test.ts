import type { TFunction } from 'i18next';
import { describe, expect, it } from 'vitest';
import { cardSchema, isNotExpired, passesLuhn } from './schemas';

const t = ((key: string) => key) as unknown as TFunction;
const NOW = new Date(Date.UTC(2026, 11, 20));
const valid = { number: '4242 4242 4242 4242', holderName: 'Ana Pérez', expiryMonth: '12', expiryYear: '2026', cvv: '123' };

describe('passesLuhn', () => {
  it('accepts known test numbers and rejects typos', () => {
    expect(passesLuhn('4242424242424242')).toBe(true);
    expect(passesLuhn('4000000000000002')).toBe(true);
    expect(passesLuhn('4242424242424241')).toBe(false);
    expect(passesLuhn('')).toBe(false);
  });
});

describe('isNotExpired', () => {
  it('is valid through the last day of the expiry month', () => {
    expect(isNotExpired(12, 2026, NOW)).toBe(true);
    expect(isNotExpired(11, 2026, NOW)).toBe(false);
  });
});

describe('cardSchema', () => {
  it('parses a valid card and coerces the expiry', () => {
    const result = cardSchema(t, NOW).safeParse(valid);
    expect(result.success && result.data.expiryMonth).toBe(12);
  });

  it('rejects bad numbers, CVVs and expired cards', () => {
    const schema = cardSchema(t, NOW);
    expect(schema.safeParse({ ...valid, number: '4242 4242 4242 4241' }).success).toBe(false);
    expect(schema.safeParse({ ...valid, cvv: '12' }).success).toBe(false);
    expect(schema.safeParse({ ...valid, expiryMonth: '11' }).success).toBe(false);
  });
});
