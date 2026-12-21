import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { useSearchParams } from 'react-router';
import { adminApi } from '../../api/endpoints/admin';
import type { Coupon, CouponRequest } from '../../api/types';
import { MutationError } from '../../components/panel/MutationError';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { TextField } from '../../components/ui/TextField';
import { exclusiveExpiryUtc, startOfDayUtc, toLastDay, toStartDay } from '../../lib/couponDates';
import { useDop } from '../../lib/useMoney';
import { useAdminCoupons, useAdminMutation } from './hooks';
import { couponSchema, type CouponValues } from './schemas';

function toValues(c?: Coupon): CouponValues {
  const today = new Date().toISOString().slice(0, 10);
  if (!c) return { code: '', type: 'Percentage', value: '', minOrderAmount: '', startDay: today, lastDay: today, usageLimit: '', isActive: true };
  return {
    code: c.code, type: c.type, value: String(c.value), minOrderAmount: c.minOrderAmount === null ? '' : String(c.minOrderAmount),
    startDay: toStartDay(c.startsAt), lastDay: toLastDay(c.expiresAt), usageLimit: c.usageLimit === null ? '' : String(c.usageLimit),
    isActive: c.isActive,
  };
}

function toRequest(v: CouponValues): CouponRequest {
  return {
    code: v.code.toUpperCase(), type: v.type, value: Number(v.value),
    minOrderAmount: v.minOrderAmount === '' ? null : Number(v.minOrderAmount),
    startsAt: startOfDayUtc(v.startDay), expiresAt: exclusiveExpiryUtc(v.lastDay),
    usageLimit: v.usageLimit === '' ? null : Number(v.usageLimit), isActive: v.isActive,
  };
}

function CouponForm({ editing, onDone }: { editing?: Coupon; onDone: () => void }) {
  const { t } = useTranslation();
  const { register, handleSubmit, formState } = useForm<CouponValues>({ resolver: zodResolver(couponSchema(t)), defaultValues: toValues(editing) });
  const save = useAdminMutation((body: CouponRequest) => (editing ? adminApi.updateCoupon(editing.id, body) : adminApi.createCoupon(body)));
  const submit = handleSubmit(async (v) => {
    if (await save.mutateAsync(toRequest(v)).catch(() => null)) onDone();
  });
  const e = formState.errors;
  return (
    <form onSubmit={(event) => void submit(event)} noValidate className="grid gap-3 sm:grid-cols-4">
      <TextField label={t('admin.code')} readOnly={Boolean(editing)} hint={editing ? t('admin.codeImmutable') : undefined}
        error={e.code?.message} {...register('code')} />
      <div>
        <label htmlFor="coupon-type" className="mb-1 block text-sm font-semibold">{t('admin.type')}</label>
        <select id="coupon-type" className="w-full rounded-md border border-navy-700/30 bg-white px-3 py-2 text-sm" {...register('type')}>
          <option value="Percentage">{t('admin.type_Percentage')}</option>
          <option value="FixedAmount">{t('admin.type_FixedAmount')}</option>
        </select>
      </div>
      <TextField label={t('admin.value')} inputMode="decimal" error={e.value?.message} {...register('value')} />
      <TextField label={t('admin.minOrder')} inputMode="decimal" error={e.minOrderAmount?.message} {...register('minOrderAmount')} />
      <TextField label={t('admin.startDay')} type="date" error={e.startDay?.message} {...register('startDay')} />
      <TextField label={t('admin.lastDay')} type="date" hint={t('admin.utcHint')} error={e.lastDay?.message} {...register('lastDay')} />
      <TextField label={t('admin.usageLimit')} inputMode="numeric" error={e.usageLimit?.message} {...register('usageLimit')} />
      <label className="flex items-center gap-2 self-center text-sm">
        <input type="checkbox" className="accent-accent-500" {...register('isActive')} />
        {t('panel.active')}
      </label>
      <div className="sm:col-span-4"><MutationError error={save.error} /></div>
      <div className="flex gap-2 sm:col-span-4">
        <Button type="submit" isLoading={formState.isSubmitting}>{t('panel.save')}</Button>
        <Button type="button" variant="secondary" onClick={onDone}>{t('address.cancel')}</Button>
      </div>
    </form>
  );
}

/** Coupon CRUD; codes are immutable and redeemed coupons cannot be deleted (D-039). */
export function AdminCouponsPage() {
  const { t } = useTranslation();
  const money = useDop();
  const [query, setQuery] = useSearchParams();
  const page = Math.max(1, Number(query.get('page')) || 1);
  const { data, isPending, isError } = useAdminCoupons(page);
  const [form, setForm] = useState<'new' | Coupon | null>(null);
  const remove = useAdminMutation((id: string) => adminApi.deleteCoupon(id));

  return (
    <div className="space-y-4">
      {form && (
        <PanelCard title={form === 'new' ? t('admin.newCoupon') : t('admin.editCoupon', { code: form.code })}>
          <CouponForm key={form === 'new' ? 'new' : form.id} editing={form === 'new' ? undefined : form} onDone={() => setForm(null)} />
        </PanelCard>
      )}
      <PanelCard title={t('admin.couponsTitle')} actions={!form && <Button type="button" onClick={() => setForm('new')}>{t('admin.newCoupon')}</Button>}>
        <MutationError error={remove.error} />
        {isPending && <Spinner label={t('guards.loading')} />}
        {isError && <Alert>{t('panel.loadError')}</Alert>}
        {data?.items.length === 0 && <p className="py-6 text-center text-navy-700">{t('panel.noData')}</p>}
        {data && data.items.length > 0 && (
          <div className="overflow-x-auto">
            <table className="w-full min-w-[640px] text-sm">
              <thead>
                <tr className="text-left text-navy-700">
                  <th className="py-2">{t('admin.code')}</th><th className="py-2">{t('admin.value')}</th><th className="py-2">{t('admin.validity')}</th>
                  <th className="py-2 text-right">{t('admin.uses')}</th><th className="py-2">{t('panel.status')}</th>
                  <th className="py-2"><span className="sr-only">{t('panel.actions')}</span></th>
                </tr>
              </thead>
              <tbody>
                {data.items.map((c) => (
                  <tr key={c.id} className="border-t border-navy-700/10">
                    <td className="py-2 font-mono font-medium">{c.code}</td>
                    <td className="py-2">{c.type === 'Percentage' ? `${c.value}%` : money(c.value)}{c.minOrderAmount !== null && <span className="block text-xs text-navy-700">{t('admin.minOrderShort', { amount: money(c.minOrderAmount) })}</span>}</td>
                    <td className="py-2">{toStartDay(c.startsAt)} → {toLastDay(c.expiresAt)}</td>
                    <td className="py-2 text-right tabular-nums">{c.usedCount}{c.usageLimit !== null && ` / ${c.usageLimit}`}</td>
                    <td className="py-2">{c.isActive ? t('panel.active') : t('panel.inactive')}</td>
                    <td className="space-x-3 py-2 text-right whitespace-nowrap">
                      <button type="button" className="text-sky-700 hover:underline" onClick={() => setForm(c)}>{t('panel.edit')}</button>
                      <button type="button" className="text-red-700 hover:underline disabled:opacity-40" disabled={c.usedCount > 0}
                        title={c.usedCount > 0 ? t('admin.couponUsed') : undefined}
                        onClick={() => { if (window.confirm(t('admin.deleteCouponConfirm', { code: c.code }))) remove.mutate(c.id); }}>
                        {t('panel.delete')}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
        {data && <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={(p) => setQuery(p > 1 ? { page: String(p) } : {})} />}
      </PanelCard>
    </div>
  );
}
