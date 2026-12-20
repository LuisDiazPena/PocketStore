import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { accountApi } from '../../api/endpoints/account';
import { toApiError } from '../../api/errors';
import type { Address } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Spinner } from '../../components/ui/Spinner';
import { TextField } from '../../components/ui/TextField';
import { addressSchema, type AddressValues } from './schemas';

const FIELDS = ['fullName', 'phone', 'line1', 'line2', 'city', 'province', 'postalCode'] as const;

function NewAddressForm({ onCreated, onCancel }: { onCreated: (a: Address) => void; onCancel?: () => void }) {
  const { t } = useTranslation();
  const client = useQueryClient();
  const { register, handleSubmit, setError, formState } = useForm<AddressValues>({
    resolver: zodResolver(addressSchema(t)),
    defaultValues: { fullName: '', phone: '', line1: '', line2: '', city: '', province: '', postalCode: '', isDefault: true },
  });
  const create = useMutation({ mutationFn: accountApi.createAddress });

  const submit = handleSubmit(async (values) => {
    try {
      const address = await create.mutateAsync({
        ...values,
        line2: values.line2 || null,
        postalCode: values.postalCode || null,
        country: 'DO',
      });
      await client.invalidateQueries({ queryKey: queryKeys.addresses });
      onCreated(address);
    } catch (error) {
      for (const [field, message] of Object.entries(toApiError(error).fieldErrors)) {
        const name = FIELDS.find((f) => f === field);
        if (name) setError(name, { message });
      }
    }
  });

  const e = formState.errors;
  return (
    <form onSubmit={(event) => void submit(event)} noValidate className="grid gap-3 sm:grid-cols-2">
      <TextField label={t('address.fullName')} autoComplete="name" error={e.fullName?.message} {...register('fullName')} />
      <TextField label={t('address.phone')} type="tel" autoComplete="tel" error={e.phone?.message} {...register('phone')} />
      <TextField label={t('address.line1')} autoComplete="address-line1" className="sm:col-span-2" error={e.line1?.message} {...register('line1')} />
      <TextField label={t('address.line2')} autoComplete="address-line2" className="sm:col-span-2" error={e.line2?.message} {...register('line2')} />
      <TextField label={t('address.city')} autoComplete="address-level2" error={e.city?.message} {...register('city')} />
      <TextField label={t('address.province')} autoComplete="address-level1" error={e.province?.message} {...register('province')} />
      <TextField label={t('address.postalCode')} autoComplete="postal-code" error={e.postalCode?.message} {...register('postalCode')} />
      <label className="flex items-center gap-2 self-end text-sm">
        <input type="checkbox" className="accent-accent-500" {...register('isDefault')} />
        {t('address.makeDefault')}
      </label>
      {create.isError && Object.keys(toApiError(create.error).fieldErrors).length === 0 && (
        <div className="sm:col-span-2"><Alert>{t('auth.genericError')}</Alert></div>
      )}
      <div className="flex gap-2 sm:col-span-2">
        <Button type="submit" isLoading={formState.isSubmitting}>{t('address.save')}</Button>
        {onCancel && <Button type="button" variant="secondary" onClick={onCancel}>{t('address.cancel')}</Button>}
      </div>
    </form>
  );
}

/** Props of {@link AddressStep}. */
export interface AddressStepProps {
  selectedId: string | undefined;
  onSelect: (id: string) => void;
}

/** Checkout step 1: pick a saved address or add one (§1 address book). */
export function AddressStep({ selectedId, onSelect }: AddressStepProps) {
  const { t } = useTranslation();
  const { data: addresses, isPending, isError } = useQuery({ queryKey: queryKeys.addresses, queryFn: accountApi.addresses });
  const [adding, setAdding] = useState(false);

  if (isPending) return <Spinner label={t('guards.loading')} />;
  if (isError) return <Alert>{t('checkout.addressLoadError')}</Alert>;
  if (addresses.length === 0 || adding) {
    return (
      <NewAddressForm
        onCreated={(a) => {
          setAdding(false);
          onSelect(a.id);
        }}
        onCancel={addresses.length > 0 ? () => setAdding(false) : undefined}
      />
    );
  }
  return (
    <fieldset className="space-y-2">
      <legend className="sr-only">{t('checkout.addressStep')}</legend>
      {addresses.map((a) => (
        <label key={a.id} className="flex cursor-pointer gap-3 rounded-md border border-navy-700/20 p-3 has-[:checked]:border-accent-500 has-[:checked]:bg-accent-300/10">
          <input type="radio" name="address" value={a.id} checked={a.id === selectedId} onChange={() => onSelect(a.id)} className="mt-1 accent-accent-500" />
          <span className="text-sm">
            <strong>{a.fullName}</strong> · {a.line1}
            {a.line2 && `, ${a.line2}`}, {a.city}, {a.province} {a.postalCode} · {a.phone}
            {a.isDefault && <span className="ml-2 rounded bg-surface px-1.5 py-0.5 text-xs">{t('address.default')}</span>}
          </span>
        </label>
      ))}
      <Button type="button" variant="ghost" onClick={() => setAdding(true)}>{t('address.add')}</Button>
    </fieldset>
  );
}
