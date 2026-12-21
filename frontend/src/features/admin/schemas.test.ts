import type { TFunction } from 'i18next';
import { describe, expect, it } from 'vitest';
import { imageSchema, newProductSchema } from '../vendor/schemas';
import { couponSchema, settingsSchema } from './schemas';

const t = ((key: string) => key) as unknown as TFunction;

const coupon = {
  code: 'VERANO-26', type: 'Percentage', value: '15', minOrderAmount: '', startDay: '2026-12-01', lastDay: '2026-12-31',
  usageLimit: '', isActive: true,
};

describe('couponSchema', () => {
  it('accepts a valid coupon with empty optional fields', () => {
    expect(couponSchema(t).safeParse(coupon).success).toBe(true);
  });

  it('rejects percentages above 100, bad codes and reversed dates', () => {
    expect(couponSchema(t).safeParse({ ...coupon, value: '150' }).success).toBe(false);
    expect(couponSchema(t).safeParse({ ...coupon, type: 'FixedAmount', value: '150' }).success).toBe(true);
    expect(couponSchema(t).safeParse({ ...coupon, code: 'a b' }).success).toBe(false);
    expect(couponSchema(t).safeParse({ ...coupon, lastDay: '2026-11-30' }).success).toBe(false);
    expect(couponSchema(t).safeParse({ ...coupon, usageLimit: '0' }).success).toBe(false);
  });
});

describe('settingsSchema', () => {
  it('requires a tax percent below 100 and a positive rate', () => {
    const valid = { taxPercent: '18', shippingFeePerVendor: '250', freeShippingThreshold: '3000', usdToDopRate: '63.5' };
    expect(settingsSchema(t).safeParse(valid).success).toBe(true);
    expect(settingsSchema(t).safeParse({ ...valid, taxPercent: '100' }).success).toBe(false);
    expect(settingsSchema(t).safeParse({ ...valid, usdToDopRate: '0' }).success).toBe(false);
    expect(settingsSchema(t).safeParse({ ...valid, shippingFeePerVendor: '1.234' }).success).toBe(false);
  });
});

describe('vendor schemas', () => {
  const product = {
    categoryId: 'c1', name: 'Lamp', brand: 'Acme', description: 'Warm light',
    firstVariant: { sku: 'LAMP-1', size: '', color: 'White', model: '', price: '1200.50', stock: '3' },
  };

  it('validates a new product with its first variant', () => {
    expect(newProductSchema(t).safeParse(product).success).toBe(true);
    expect(newProductSchema(t).safeParse({ ...product, firstVariant: { ...product.firstVariant, price: '0' } }).success).toBe(false);
    expect(newProductSchema(t).safeParse({ ...product, firstVariant: { ...product.firstVariant, sku: 'LAMP 1' } }).success).toBe(false);
    expect(newProductSchema(t).safeParse({ ...product, firstVariant: { ...product.firstVariant, stock: '-1' } }).success).toBe(false);
  });

  it('only accepts images from allowlisted https hosts', () => {
    const image = { url: 'https://placehold.co/800x800', altText: 'Lamp', isMain: true };
    expect(imageSchema(t).safeParse(image).success).toBe(true);
    expect(imageSchema(t).safeParse({ ...image, url: 'http://placehold.co/800x800' }).success).toBe(false);
    expect(imageSchema(t).safeParse({ ...image, url: 'https://evil.example/x.png' }).success).toBe(false);
  });
});
