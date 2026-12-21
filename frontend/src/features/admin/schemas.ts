import type { TFunction } from 'i18next';
import { z } from 'zod';
import { integerText, moneyText, requiredText } from '../../lib/formRules';

/**
 * Category form mirroring `CategoryRequestValidator`; `parentId` is empty for a root.
 * @param t - Translator for messages.
 */
export const categorySchema = (t: TFunction) =>
  z.object({
    name: requiredText(t, 100),
    parentId: z.string(),
    sortOrder: integerText(t, 0, 10_000),
  });

/**
 * Coupon form mirroring `CouponRequestValidator`; days are inclusive and converted to UTC on submit (D-024).
 * @param t - Translator for messages.
 */
export const couponSchema = (t: TFunction) =>
  z
    .object({
      code: z.string().trim().regex(/^[A-Za-z0-9_-]{3,32}$/u, t('validation.couponCode')),
      type: z.enum(['Percentage', 'FixedAmount']),
      value: moneyText(t),
      minOrderAmount: z.union([z.literal(''), moneyText(t, false)]),
      startDay: z.string().regex(/^\d{4}-\d{2}-\d{2}$/u, t('validation.required')),
      lastDay: z.string().regex(/^\d{4}-\d{2}-\d{2}$/u, t('validation.required')),
      usageLimit: z.union([z.literal(''), integerText(t, 1, 1_000_000_000)]),
      isActive: z.boolean(),
    })
    .refine((c) => c.type !== 'Percentage' || Number(c.value) <= 100, { path: ['value'], message: t('validation.percentMax') })
    .refine((c) => c.lastDay >= c.startDay, { path: ['lastDay'], message: t('validation.dateOrder') });

/**
 * Store settings mirroring `StoreSettingsValidator`; the tax rate is typed as a percentage.
 * @param t - Translator for messages.
 */
export const settingsSchema = (t: TFunction) =>
  z.object({
    taxPercent: z
      .string()
      .trim()
      .regex(/^\d{1,2}(\.\d{1,2})?$/u, t('validation.taxPercent')),
    shippingFeePerVendor: moneyText(t, false),
    freeShippingThreshold: moneyText(t, false),
    usdToDopRate: z
      .string()
      .trim()
      .regex(/^\d{1,5}(\.\d{1,4})?$/u, t('validation.rate'))
      .refine((v) => Number(v) > 0, t('validation.positive')),
  });

/** Category form values. */
export type CategoryValues = z.infer<ReturnType<typeof categorySchema>>;
/** Coupon form values. */
export type CouponValues = z.infer<ReturnType<typeof couponSchema>>;
/** Settings form values. */
export type SettingsValues = z.infer<ReturnType<typeof settingsSchema>>;
