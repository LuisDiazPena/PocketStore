import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { adminApi } from '../../api/endpoints/admin';
import type { StoreSettings } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { MutationError } from '../../components/panel/MutationError';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Spinner } from '../../components/ui/Spinner';
import { TextField } from '../../components/ui/TextField';
import { useAdminMutation, useAdminSettings } from './hooks';
import { settingsSchema, type SettingsValues } from './schemas';

function toValues(s: StoreSettings): SettingsValues {
  return {
    taxPercent: String(Number((s.taxRate * 100).toFixed(2))),
    shippingFeePerVendor: s.shippingFeePerVendor.toFixed(2),
    freeShippingThreshold: s.freeShippingThreshold.toFixed(2),
    usdToDopRate: String(s.usdToDopRate),
  };
}

function SettingsForm({ settings }: { settings: StoreSettings }) {
  const { t } = useTranslation();
  const { register, handleSubmit, formState, reset } = useForm<SettingsValues>({ resolver: zodResolver(settingsSchema(t)), defaultValues: toValues(settings) });
  const save = useAdminMutation(adminApi.updateSettings, [queryKeys.publicSettings]);
  const submit = handleSubmit(async (v) => {
    const updated = await save.mutateAsync({
      // Percent with 2 decimals → rate with 4 decimals, the column's scale.
      taxRate: Number((Number(v.taxPercent) / 100).toFixed(4)),
      shippingFeePerVendor: Number(v.shippingFeePerVendor),
      freeShippingThreshold: Number(v.freeShippingThreshold),
      usdToDopRate: Number(v.usdToDopRate),
    }).catch(() => null);
    if (updated) reset(toValues(updated));
  });
  const e = formState.errors;
  return (
    <form onSubmit={(event) => void submit(event)} noValidate className="grid max-w-2xl gap-3 sm:grid-cols-2">
      <TextField label={t('admin.taxPercent')} inputMode="decimal" error={e.taxPercent?.message} {...register('taxPercent')} />
      <TextField label={t('admin.usdRate')} inputMode="decimal" hint={t('admin.usdRateHint')} error={e.usdToDopRate?.message} {...register('usdToDopRate')} />
      <TextField label={t('admin.shippingFee')} inputMode="decimal" error={e.shippingFeePerVendor?.message} {...register('shippingFeePerVendor')} />
      <TextField label={t('admin.freeShipping')} inputMode="decimal" error={e.freeShippingThreshold?.message} {...register('freeShippingThreshold')} />
      <p className="text-xs text-navy-700 sm:col-span-2">{t('admin.settingsNote')}</p>
      <div className="sm:col-span-2"><MutationError error={save.error} /></div>
      <div className="flex items-center gap-3 sm:col-span-2">
        <Button type="submit" isLoading={formState.isSubmitting} disabled={!formState.isDirty}>{t('panel.save')}</Button>
        {save.isSuccess && !formState.isDirty && <span role="status" className="text-sm text-green-800">{t('panel.saved')}</span>}
      </div>
    </form>
  );
}

/** Store settings: tax, shipping fee, free-shipping threshold, USD rate (new orders only; past orders keep their snapshot). */
export function AdminSettingsPage() {
  const { t } = useTranslation();
  const { data, isPending, isError } = useAdminSettings();
  return (
    <PanelCard title={t('admin.settingsTitle')}>
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('panel.loadError')}</Alert>}
      {data && <SettingsForm settings={data} />}
    </PanelCard>
  );
}
