import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import type { CardDetails } from '../../api/types';
import { TextField } from '../../components/ui/TextField';
import { cardSchema, type CardInput, type CardValues } from './schemas';

/** Props of {@link CardForm}. */
export interface CardFormProps {
  id: string;
  onValid: (card: CardDetails) => void;
  serverError?: string;
}

const thisYear = new Date().getFullYear();
const YEARS = Array.from({ length: 12 }, (_, i) => thisYear + i);
const selectClass = 'w-full rounded-md border border-navy-700/30 bg-white px-2 py-2 text-sm';

/**
 * Mock card fields (§5). The values live only in this form and the request body; nothing is stored
 * client-side, and the API keeps only the last 4 digits and the brand.
 */
export function CardForm({ id, onValid, serverError }: CardFormProps) {
  const { t } = useTranslation();
  const { register, handleSubmit, formState } = useForm<CardInput, unknown, CardValues>({
    resolver: zodResolver(cardSchema(t)),
    defaultValues: { number: '', holderName: '', expiryMonth: '', expiryYear: String(thisYear + 1), cvv: '' },
  });
  const e = formState.errors;
  const submit = handleSubmit((v) => onValid({ ...v, number: v.number.replace(/[ -]/gu, '') }));
  return (
    <form id={id} onSubmit={(event) => void submit(event)} noValidate autoComplete="off" className="grid gap-3 sm:grid-cols-2">
      <TextField
        label={t('checkout.cardNumber')}
        inputMode="numeric"
        autoComplete="cc-number"
        className="sm:col-span-2"
        hint={t('checkout.cardHint')}
        error={e.number?.message ?? serverError}
        {...register('number')}
      />
      <TextField label={t('checkout.cardHolder')} autoComplete="cc-name" className="sm:col-span-2" error={e.holderName?.message} {...register('holderName')} />
      <fieldset className="sm:col-span-1">
        <legend className="mb-1 text-sm font-semibold">{t('checkout.expiry')}</legend>
        <div className="flex gap-2">
          <label className="sr-only" htmlFor={`${id}-month`}>{t('checkout.month')}</label>
          <select id={`${id}-month`} className={selectClass} autoComplete="cc-exp-month" aria-invalid={e.expiryMonth ? true : undefined} {...register('expiryMonth')}>
            <option value="">{t('checkout.month')}</option>
            {Array.from({ length: 12 }, (_, i) => i + 1).map((m) => (
              <option key={m} value={m}>{String(m).padStart(2, '0')}</option>
            ))}
          </select>
          <label className="sr-only" htmlFor={`${id}-year`}>{t('checkout.year')}</label>
          <select id={`${id}-year`} className={selectClass} autoComplete="cc-exp-year" {...register('expiryYear')}>
            {YEARS.map((y) => (
              <option key={y} value={y}>{y}</option>
            ))}
          </select>
        </div>
        {e.expiryMonth && <p role="alert" className="mt-1 text-xs text-red-700">{e.expiryMonth.message || t('checkout.cardExpired')}</p>}
      </fieldset>
      <TextField label={t('checkout.cvv')} inputMode="numeric" autoComplete="cc-csc" maxLength={4} error={e.cvv?.message} {...register('cvv')} />
    </form>
  );
}
