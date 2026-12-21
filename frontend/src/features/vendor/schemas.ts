import type { TFunction } from 'i18next';
import { z } from 'zod';
import { integerText, moneyText, optionalText, requiredText } from '../../lib/formRules';
import { isAllowedImageUrl } from '../auth/schemas';

/** Highest stock the API accepts per variant. */
export const MAX_STOCK = 1_000_000;

/**
 * Product details mirroring `UpdateProductRequestValidator`.
 * @param t - Translator for messages.
 */
export const productDetailsSchema = (t: TFunction) =>
  z.object({
    categoryId: z.string().min(1, t('validation.required')),
    name: requiredText(t, 200),
    brand: requiredText(t, 100),
    description: requiredText(t, 4000),
    isActive: z.boolean(),
  });

/**
 * Variant options and price mirroring `UpdateVariantRequestValidator`.
 * @param t - Translator for messages.
 */
export const variantEditSchema = (t: TFunction) =>
  z.object({
    size: optionalText(t, 50),
    color: optionalText(t, 50),
    model: optionalText(t, 50),
    price: moneyText(t),
    isActive: z.boolean(),
  });

/**
 * New variant mirroring `VariantRequestValidator`.
 * @param t - Translator for messages.
 */
export const newVariantSchema = (t: TFunction) =>
  z.object({
    sku: requiredText(t, 64).regex(/^[A-Za-z0-9_-]+$/u, t('validation.sku')),
    size: optionalText(t, 50),
    color: optionalText(t, 50),
    model: optionalText(t, 50),
    price: moneyText(t),
    stock: integerText(t, 0, MAX_STOCK),
  });

/**
 * New product: details plus its first variant (`CreateProductRequestValidator`).
 * @param t - Translator for messages.
 */
export const newProductSchema = (t: TFunction) =>
  productDetailsSchema(t).omit({ isActive: true }).extend({ firstVariant: newVariantSchema(t) });

/**
 * Image by URL, checked against the §7 allowlist before the API checks it again.
 * @param t - Translator for messages.
 */
export const imageSchema = (t: TFunction) =>
  z.object({
    url: z.string().trim().min(1, t('validation.required')).refine(isAllowedImageUrl, t('validation.httpsUrl')),
    altText: requiredText(t, 200),
    isMain: z.boolean(),
  });

/**
 * Specification rows (`ReplaceSpecificationsRequestValidator`): at most 30.
 * @param t - Translator for messages.
 */
export const specsSchema = (t: TFunction) =>
  z.object({
    specifications: z.array(z.object({ key: requiredText(t, 100), value: requiredText(t, 500) })).max(30, t('validation.maxItems', { max: 30 })),
  });

/** Product details form values. */
export type ProductDetailsValues = z.infer<ReturnType<typeof productDetailsSchema>>;
/** Variant edit form values. */
export type VariantEditValues = z.infer<ReturnType<typeof variantEditSchema>>;
/** New variant form values. */
export type NewVariantValues = z.infer<ReturnType<typeof newVariantSchema>>;
/** New product form values. */
export type NewProductValues = z.infer<ReturnType<typeof newProductSchema>>;
/** Image form values. */
export type ImageValues = z.infer<ReturnType<typeof imageSchema>>;
/** Specifications form values. */
export type SpecsValues = z.infer<ReturnType<typeof specsSchema>>;
