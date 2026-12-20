import type { TFunction } from 'i18next';
import { z } from 'zod';

const ALLOWED_IMAGE_HOSTS = ['images.unsplash.com', 'placehold.co'];

/**
 * Checks a logo URL against the same rules as the API image allowlist (§7).
 * @param value - URL to check.
 * @returns True for an https URL on an allowed host, at most 2048 characters.
 */
export function isAllowedImageUrl(value: string): boolean {
  if (value.length > 2048) return false;
  try {
    const url = new URL(value);
    return url.protocol === 'https:' && ALLOWED_IMAGE_HOSTS.includes(url.hostname);
  } catch {
    return false;
  }
}

const email = (t: TFunction) =>
  z.string().trim().min(1, t('validation.required')).max(256, t('validation.max', { max: 256 })).email(t('validation.email'));

// Mirrors the API password policy (D-025) so most errors appear before a round trip.
const strongPassword = (t: TFunction) =>
  z
    .string()
    .min(10, t('validation.passwordMin'))
    .max(128, t('validation.max', { max: 128 }))
    .refine((p) => /[A-Z]/u.test(p) && /[a-z]/u.test(p) && /\d/u.test(p), t('validation.passwordClasses'));

const name = (t: TFunction) => z.string().trim().min(1, t('validation.required')).max(100, t('validation.max', { max: 100 }));

/**
 * Login form schema.
 * @param t - Translator for messages.
 * @returns The zod schema.
 */
export const loginSchema = (t: TFunction) =>
  z.object({
    email: email(t),
    password: z.string().min(1, t('validation.required')).max(128, t('validation.max', { max: 128 })),
  });

const registerShape = (t: TFunction) => ({
  firstName: name(t),
  lastName: name(t),
  email: email(t),
  password: strongPassword(t),
  confirmPassword: z.string(),
});

const passwordsMatch = (t: TFunction) => ({
  check: (v: { password: string; confirmPassword: string }) => v.password === v.confirmPassword,
  params: { message: t('validation.passwordMismatch'), path: ['confirmPassword'] },
});

/**
 * Customer registration schema.
 * @param t - Translator for messages.
 * @returns The zod schema.
 */
export const registerSchema = (t: TFunction) => {
  const match = passwordsMatch(t);
  return z.object(registerShape(t)).refine(match.check, match.params);
};

/**
 * Vendor application schema.
 * @param t - Translator for messages.
 * @returns The zod schema.
 */
export const vendorSchema = (t: TFunction) => {
  const match = passwordsMatch(t);
  return z
    .object({
      ...registerShape(t),
      storeName: z.string().trim().min(1, t('validation.required')).max(120, t('validation.max', { max: 120 })),
      storeDescription: z.string().trim().min(1, t('validation.required')).max(2000, t('validation.max', { max: 2000 })),
      logoUrl: z
        .string()
        .trim()
        .refine((v) => v === '' || isAllowedImageUrl(v), t('validation.httpsUrl')),
    })
    .refine(match.check, match.params);
};

/** Login form values. */
export type LoginValues = z.infer<ReturnType<typeof loginSchema>>;
/** Registration form values. */
export type RegisterValues = z.infer<ReturnType<typeof registerSchema>>;
/** Vendor application form values. */
export type VendorValues = z.infer<ReturnType<typeof vendorSchema>>;
