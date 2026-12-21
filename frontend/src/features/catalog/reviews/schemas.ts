import type { TFunction } from 'i18next';
import { z } from 'zod';
import { requiredText } from '../../../lib/formRules';

/** Limits mirroring the `Review` entity. */
export const REVIEW_LIMITS = { title: 120, body: 2000 } as const;

/**
 * Review form mirroring `CreateReviewRequestValidator`; the rating is a radio value "1"–"5".
 * @param t - Translator for messages.
 */
export const reviewSchema = (t: TFunction) =>
  z.object({
    rating: z.enum(['1', '2', '3', '4', '5'], { error: t('reviews.ratingRequired') }),
    title: requiredText(t, REVIEW_LIMITS.title),
    body: requiredText(t, REVIEW_LIMITS.body),
  });

/** Values of the review form. */
export type ReviewFormValues = z.infer<ReturnType<typeof reviewSchema>>;
