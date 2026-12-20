import type { TFunction } from 'i18next';
import { z } from 'zod';

/**
 * Luhn checksum, mirroring the API's mock card rule (§5) so typos are caught before submitting.
 * @param digits - Card number digits only.
 * @returns True when the checksum is valid.
 */
export function passesLuhn(digits: string): boolean {
  let sum = 0;
  for (let i = 0; i < digits.length; i++) {
    let d = Number(digits[digits.length - 1 - i]);
    if (i % 2 === 1) {
      d *= 2;
      if (d > 9) d -= 9;
    }
    sum += d;
  }
  return digits.length > 0 && sum % 10 === 0;
}

/**
 * Whether a card expiring at the end of `month/year` is still valid at `now`.
 * @param month - 1–12.
 * @param year - Four-digit year.
 * @param now - Current time.
 * @returns True until the last day of the expiry month (UTC), as the API checks.
 */
export function isNotExpired(month: number, year: number, now: Date): boolean {
  return Date.UTC(year, month, 1) > now.getTime();
}

/**
 * Address form schema mirroring `AddressRequestValidator`.
 * @param t - Translator for messages.
 */
export const addressSchema = (t: TFunction) => {
  const required = (max: number) => z.string().trim().min(1, t('validation.required')).max(max, t('validation.max', { max }));
  return z.object({
    fullName: required(100),
    phone: required(100),
    line1: required(200),
    line2: z.string().trim().max(200, t('validation.max', { max: 200 })),
    city: required(100),
    province: required(100),
    postalCode: z.string().trim().max(20, t('validation.max', { max: 20 })),
    isDefault: z.boolean(),
  });
};

/**
 * Mock card schema mirroring `PlaceOrderRequestValidator` plus the Luhn check.
 * @param t - Translator for messages.
 * @param now - Current time for the expiry check.
 */
export const cardSchema = (t: TFunction, now: Date = new Date()) =>
  z
    .object({
      number: z
        .string()
        .trim()
        .regex(/^[0-9 -]{12,23}$/u, t('checkout.cardInvalid'))
        .refine((v) => {
          const digits = v.replace(/[ -]/gu, '');
          return digits.length >= 12 && digits.length <= 19 && passesLuhn(digits);
        }, t('checkout.cardInvalid')),
      holderName: z.string().trim().min(1, t('validation.required')).max(100, t('validation.max', { max: 100 })),
      expiryMonth: z.coerce.number().int().min(1).max(12),
      expiryYear: z.coerce.number().int().min(2000).max(2100),
      cvv: z.string().regex(/^[0-9]{3,4}$/u, t('checkout.cvvInvalid')),
    })
    .refine((c) => isNotExpired(c.expiryMonth, c.expiryYear, now), { path: ['expiryMonth'], message: t('checkout.cardExpired') });

/** Address form values. */
export type AddressValues = z.infer<ReturnType<typeof addressSchema>>;

/** Card form values after parsing. */
export type CardValues = z.output<ReturnType<typeof cardSchema>>;

/** Card form values as typed. */
export type CardInput = z.input<ReturnType<typeof cardSchema>>;
