import type { TFunction } from 'i18next';
import { z } from 'zod';

/**
 * Required trimmed text with a maximum length.
 * @param t - Translator for messages.
 * @param max - Maximum length (mirrors the entity limit).
 */
export const requiredText = (t: TFunction, max: number) =>
  z.string().trim().min(1, t('validation.required')).max(max, t('validation.max', { max }));

/**
 * Optional trimmed text with a maximum length (empty allowed).
 * @param t - Translator for messages.
 * @param max - Maximum length.
 */
export const optionalText = (t: TFunction, max: number) => z.string().trim().max(max, t('validation.max', { max }));

/**
 * Money typed as text: up to 8 integer digits and 2 decimals (`MoneyAmount`), optionally > 0.
 * Kept as a string so the input never shows `NaN`; converted with `Number` on submit.
 * @param t - Translator for messages.
 * @param positive - Whether zero is rejected.
 */
export const moneyText = (t: TFunction, positive = true) =>
  z
    .string()
    .trim()
    .regex(/^\d{1,8}(\.\d{1,2})?$/u, t('validation.money'))
    .refine((v) => !positive || Number(v) > 0, t('validation.positive'));

/**
 * Whole number typed as text within a range.
 * @param t - Translator for messages.
 * @param min - Inclusive minimum.
 * @param max - Inclusive maximum.
 */
export const integerText = (t: TFunction, min: number, max: number) =>
  z
    .string()
    .trim()
    .regex(/^\d{1,9}$/u, t('validation.integer', { min, max }))
    .refine((v) => Number(v) >= min && Number(v) <= max, t('validation.integer', { min, max }));

/**
 * Empty string → null, otherwise the trimmed value; for optional API fields.
 * @param value - Form value.
 */
export const orNull = (value: string): string | null => (value.trim() === '' ? null : value.trim());
