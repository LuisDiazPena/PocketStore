import type { TFunction } from 'i18next';
import { describe, expect, it } from 'vitest';
import { isAllowedImageUrl, registerSchema, vendorSchema } from './schemas';

const t = ((key: string) => key) as unknown as TFunction;
const base = { firstName: 'Ana', lastName: 'Diaz', email: 'ana@example.com', password: 'Secret12345', confirmPassword: 'Secret12345' };

describe('auth schemas', () => {
  it('accepts a valid registration', () => {
    expect(registerSchema(t).safeParse(base).success).toBe(true);
  });

  it.each(['short1A', 'alllowercase1', 'ALLUPPERCASE1', 'NoDigitsHere'])('rejects weak password %s', (password) => {
    expect(registerSchema(t).safeParse({ ...base, password, confirmPassword: password }).success).toBe(false);
  });

  it('rejects mismatched confirmation on the confirm field', () => {
    const result = registerSchema(t).safeParse({ ...base, confirmPassword: 'Other12345x' });
    expect(result.success).toBe(false);
    expect(result.error?.issues[0]?.path).toEqual(['confirmPassword']);
  });

  it('allows an empty logo and rejects hosts outside the allowlist', () => {
    const vendor = { ...base, storeName: 'Tienda', storeDescription: 'Desc', logoUrl: '' };
    expect(vendorSchema(t).safeParse(vendor).success).toBe(true);
    expect(vendorSchema(t).safeParse({ ...vendor, logoUrl: 'https://evil.example/logo.png' }).success).toBe(false);
  });

  it('only allows https image hosts from the allowlist', () => {
    expect(isAllowedImageUrl('https://placehold.co/200x200')).toBe(true);
    expect(isAllowedImageUrl('http://placehold.co/200x200')).toBe(false);
    expect(isAllowedImageUrl('not a url')).toBe(false);
  });
});
