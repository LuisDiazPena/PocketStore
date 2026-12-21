import { zodResolver } from '@hookform/resolvers/zod';
import { Star } from 'lucide-react';
import { useForm, useWatch } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { MutationError } from '../../../components/panel/MutationError';
import { Button } from '../../../components/ui/Button';
import { TextAreaField, TextField } from '../../../components/ui/TextField';
import { useCreateReview } from './hooks';
import { REVIEW_LIMITS, reviewSchema, type ReviewFormValues } from './schemas';

const RATINGS = ['1', '2', '3', '4', '5'] as const;

/** Verified-buyer review form; the review is created as Pending until an admin approves it. */
export function ReviewForm({ productId }: { productId: string }) {
  const { t } = useTranslation();
  const create = useCreateReview(productId);
  const { register, handleSubmit, formState, control } = useForm<ReviewFormValues>({
    resolver: zodResolver(reviewSchema(t)),
    defaultValues: { title: '', body: '' },
  });
  const selected = Number(useWatch({ control, name: 'rating' }) ?? 0);
  const submit = handleSubmit(async (v) => {
    await create.mutateAsync({ rating: Number(v.rating), title: v.title, body: v.body }).catch(() => null);
  });
  const e = formState.errors;

  return (
    <form onSubmit={(event) => void submit(event)} noValidate className="space-y-3 rounded-md border border-navy-700/15 p-4">
      <h3 className="font-semibold">{t('reviews.writeTitle')}</h3>
      <fieldset aria-describedby={e.rating ? 'review-rating-error' : undefined}>
        <legend className="mb-1 text-sm font-medium">{t('reviews.rating')}</legend>
        <div className="flex gap-1">
          {RATINGS.map((r) => (
            <label key={r} className="cursor-pointer rounded has-focus-visible:outline-2 has-focus-visible:outline-accent-500">
              <input type="radio" value={r} {...register('rating')} className="sr-only" />
              <Star aria-hidden="true" className={`size-7 text-accent-500 ${Number(r) <= selected ? 'fill-accent-500' : ''}`} />
              <span className="sr-only">{t('reviews.starsOption', { count: Number(r) })}</span>
            </label>
          ))}
        </div>
        {e.rating && <p id="review-rating-error" role="alert" className="mt-1 text-xs text-red-700">{e.rating.message}</p>}
      </fieldset>
      <TextField label={t('reviews.title')} maxLength={REVIEW_LIMITS.title} error={e.title?.message} {...register('title')} />
      <TextAreaField label={t('reviews.body')} rows={4} maxLength={REVIEW_LIMITS.body} error={e.body?.message} {...register('body')} />
      <MutationError error={create.error} />
      <Button type="submit" isLoading={create.isPending}>{t('reviews.submit')}</Button>
    </form>
  );
}
