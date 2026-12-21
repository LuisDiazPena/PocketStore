import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { vendorApi } from '../../../api/endpoints/vendor';
import type { ProductVariant, VendorProduct } from '../../../api/types';
import { MutationError } from '../../../components/panel/MutationError';
import { PanelCard } from '../../../components/panel/PanelShell';
import { Button } from '../../../components/ui/Button';
import { TextField } from '../../../components/ui/TextField';
import { orNull } from '../../../lib/formRules';
import { useDop } from '../../../lib/useMoney';
import { useProductMutation } from '../hooks';
import { MAX_STOCK, newVariantSchema, variantEditSchema, type NewVariantValues, type VariantEditValues } from '../schemas';

function StockEditor({ productId, variant }: { productId: string; variant: ProductVariant }) {
  const { t } = useTranslation();
  const [stock, setStock] = useState(String(variant.stock));
  const save = useProductMutation(productId, (value: number) => vendorApi.updateStock(variant.id, value));
  const parsed = /^\d{1,7}$/u.test(stock) ? Number(stock) : NaN;
  const valid = Number.isInteger(parsed) && parsed <= MAX_STOCK;
  return (
    <form
      className="flex items-end gap-2"
      onSubmit={(event) => {
        event.preventDefault();
        if (valid) save.mutate(parsed);
      }}
    >
      <TextField label={t('vendor.stock')} inputMode="numeric" className="w-24" value={stock}
        error={valid ? undefined : t('validation.integer', { min: 0, max: MAX_STOCK })} onChange={(e) => setStock(e.target.value)} />
      <Button type="submit" variant="secondary" isLoading={save.isPending} disabled={!valid || parsed === variant.stock}>
        {t('vendor.updateStock')}
      </Button>
      <MutationError error={save.error} />
    </form>
  );
}

function VariantRow({ productId, variant }: { productId: string; variant: ProductVariant }) {
  const { t } = useTranslation();
  const money = useDop();
  const [editing, setEditing] = useState(false);
  const { register, handleSubmit, formState } = useForm<VariantEditValues>({
    resolver: zodResolver(variantEditSchema(t)),
    defaultValues: {
      size: variant.size ?? '', color: variant.color ?? '', model: variant.model ?? '',
      price: variant.price.toFixed(2), isActive: variant.isActive,
    },
  });
  const save = useProductMutation(productId, (v: VariantEditValues) =>
    vendorApi.updateVariant(variant.id, {
      size: orNull(v.size), color: orNull(v.color), model: orNull(v.model), price: Number(v.price), isActive: v.isActive,
    }));
  const submit = handleSubmit(async (v) => {
    if (await save.mutateAsync(v).catch(() => null)) setEditing(false);
  });
  const e = formState.errors;

  return (
    <li className="space-y-3 border-t border-navy-700/10 py-3">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="text-sm">
          <span className="font-mono font-medium">{variant.sku}</span>
          {variant.label && <span className="ml-2 text-navy-700">{variant.label}</span>}
          <span className="ml-3 tabular-nums">{money(variant.price)}</span>
          {!variant.isActive && <span className="ml-2 rounded bg-surface px-1.5 py-0.5 text-xs">{t('panel.inactive')}</span>}
        </div>
        <Button type="button" variant="ghost" onClick={() => setEditing((v) => !v)} aria-expanded={editing}>
          {editing ? t('address.cancel') : t('panel.edit')}
        </Button>
      </div>
      <StockEditor productId={productId} variant={variant} />
      {editing && (
        <form onSubmit={(event) => void submit(event)} noValidate className="grid gap-3 rounded-md bg-surface/60 p-3 sm:grid-cols-4">
          <TextField label={t('vendor.size')} error={e.size?.message} {...register('size')} />
          <TextField label={t('vendor.color')} error={e.color?.message} {...register('color')} />
          <TextField label={t('vendor.model')} error={e.model?.message} {...register('model')} />
          <TextField label={t('vendor.priceDop')} inputMode="decimal" error={e.price?.message} {...register('price')} />
          <label className="flex items-center gap-2 text-sm sm:col-span-4">
            <input type="checkbox" className="accent-accent-500" {...register('isActive')} />
            {t('vendor.variantActive')}
          </label>
          <div className="sm:col-span-4"><MutationError error={save.error} /></div>
          <div className="sm:col-span-4"><Button type="submit" isLoading={formState.isSubmitting}>{t('panel.save')}</Button></div>
        </form>
      )}
    </li>
  );
}

function AddVariantForm({ productId }: { productId: string }) {
  const { t } = useTranslation();
  const empty: NewVariantValues = { sku: '', size: '', color: '', model: '', price: '', stock: '0' };
  const { register, handleSubmit, formState, reset } = useForm<NewVariantValues>({ resolver: zodResolver(newVariantSchema(t)), defaultValues: empty });
  const add = useProductMutation(productId, (v: NewVariantValues) =>
    vendorApi.addVariant(productId, {
      sku: v.sku.toUpperCase(), size: orNull(v.size), color: orNull(v.color), model: orNull(v.model),
      price: Number(v.price), stock: Number(v.stock),
    }));
  const submit = handleSubmit(async (v) => {
    if (await add.mutateAsync(v).catch(() => null)) reset(empty);
  });
  const e = formState.errors;
  return (
    <form onSubmit={(event) => void submit(event)} noValidate className="mt-4 grid gap-3 border-t border-navy-700/10 pt-4 sm:grid-cols-3">
      <h3 className="font-semibold sm:col-span-3">{t('vendor.addVariant')}</h3>
      <TextField label={t('vendor.sku')} error={e.sku?.message} {...register('sku')} />
      <TextField label={t('vendor.priceDop')} inputMode="decimal" error={e.price?.message} {...register('price')} />
      <TextField label={t('vendor.stock')} inputMode="numeric" error={e.stock?.message} {...register('stock')} />
      <TextField label={t('vendor.size')} error={e.size?.message} {...register('size')} />
      <TextField label={t('vendor.color')} error={e.color?.message} {...register('color')} />
      <TextField label={t('vendor.model')} error={e.model?.message} {...register('model')} />
      <div className="sm:col-span-3"><MutationError error={add.error} /></div>
      <div className="sm:col-span-3"><Button type="submit" variant="secondary" isLoading={formState.isSubmitting}>{t('vendor.addVariant')}</Button></div>
    </form>
  );
}

/** Variant list with per-variant stock PATCH and option/price edits, plus a form to add variants. */
export function VariantsSection({ product }: { product: VendorProduct }) {
  const { t } = useTranslation();
  return (
    <PanelCard title={t('vendor.variants')}>
      <ul>
        {product.variants.map((v) => <VariantRow key={`${v.id}-${v.price}-${v.isActive}-${v.label}`} productId={product.id} variant={v} />)}
      </ul>
      <AddVariantForm productId={product.id} />
    </PanelCard>
  );
}
