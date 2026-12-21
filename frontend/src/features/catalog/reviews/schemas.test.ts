import type { TFunction } from 'i18next';
import { describe, expect, it } from 'vitest';
import { REVIEW_LIMITS, reviewSchema } from './schemas';

const t = ((key: string) => key) as unknown as TFunction;
const valid = { rating: '4', title: 'Great lamp', body: 'Bright and quiet.' };

describe('reviewSchema', () => {
  it('accepts a rating from 1 to 5 with title and body, trimming text', () => {
    const parsed = reviewSchema(t).safeParse({ ...valid, title: '  Great lamp  ' });
    expect(parsed.success && parsed.data.title).toBe('Great lamp');
  });

  it('rejects a missing or out-of-range rating', () => {
    expect(reviewSchema(t).safeParse({ ...valid, rating: undefined }).success).toBe(false);
    expect(reviewSchema(t).safeParse({ ...valid, rating: '0' }).success).toBe(false);
    expect(reviewSchema(t).safeParse({ ...valid, rating: '6' }).success).toBe(false);
  });

  it('mirrors the entity length limits and requires non-blank text', () => {
    expect(reviewSchema(t).safeParse({ ...valid, title: '   ' }).success).toBe(false);
    expect(reviewSchema(t).safeParse({ ...valid, title: 'x'.repeat(REVIEW_LIMITS.title + 1) }).success).toBe(false);
    expect(reviewSchema(t).safeParse({ ...valid, body: 'x'.repeat(REVIEW_LIMITS.body) }).success).toBe(true);
    expect(reviewSchema(t).safeParse({ ...valid, body: 'x'.repeat(REVIEW_LIMITS.body + 1) }).success).toBe(false);
  });
});
