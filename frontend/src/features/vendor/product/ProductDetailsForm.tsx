import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { vendorApi } from '../../../api/endpoints/vendor';
import type { VendorProduct } from '../../../api/types';
import { CategorySelect } from '../../../components/panel/CategorySelect';
import { MutationError } from '../../../components/panel/MutationError';
import { PanelCard } from '../../../components/panel/PanelShell';
import { Button } from '../../../components/ui/Button';
import { TextAreaField, TextField } from '../../../components/ui/TextField';
import { useCategories } from '../../catalog/hooks';
import { useProductMutation } from '../hooks';
import { productDetailsSchema, type ProductDetailsValues } from '../schemas';

/** Edits a product's name, brand, category, description and listing flag. */
export function ProductDetailsForm({ product }: { product: VendorProduct }) {
  const { t } = useTranslation();
  const categories = useCategories().data ?? [];
  const { register, handleSubmit, formState, reset } = useForm<ProductDetailsValues>({
    resolver: zodResolver(productDetailsSchema(t)),
    values: {
      categoryId: product.categoryId, name: product.name, brand: product.brand,
      description: product.description, isActive: product.isActive,
    },
  });
  const save = useProductMutation(product.id, (v: ProductDetailsValues) => vendorApi.updateProduct(product.id, v));
  const submit = handleSubmit(async (v) => {
    const updated = await save.mutateAsync(v).catch(() => null);
    if (updated) reset(v);
  });
  const e = formState.errors;
  return (
    <PanelCard
      title={t('vendor.details')}
      actions={product.isActive ? <Link to={`/p/${product.slug}`} className="text-sm text-sky-700 hover:underline">{t('vendor.viewInStore')}</Link> : undefined}
    >
      <form onSubmit={(event) => void submit(event)} noValidate className="grid gap-3 sm:grid-cols-2">
        <TextField label={t('vendor.name')} error={e.name?.message} {...register('name')} />
        <TextField label={t('vendor.brand')} error={e.brand?.message} {...register('brand')} />
        <CategorySelect label={t('vendor.category')} emptyLabel={t('vendor.chooseCategory')} categories={categories}
          error={e.categoryId?.message} className="sm:col-span-2" {...register('categoryId')} />
        <TextAreaField label={t('vendor.description')} className="sm:col-span-2" error={e.description?.message} {...register('description')} />
        <label className="flex items-center gap-2 text-sm sm:col-span-2">
          <input type="checkbox" className="accent-accent-500" {...register('isActive')} />
          {t('vendor.listed')}
        </label>
        <div className="sm:col-span-2"><MutationError error={save.error} /></div>
        <div className="flex items-center gap-3 sm:col-span-2">
          <Button type="submit" isLoading={formState.isSubmitting} disabled={!formState.isDirty}>{t('panel.save')}</Button>
          {save.isSuccess && !formState.isDirty && <span role="status" className="text-sm text-green-800">{t('panel.saved')}</span>}
        </div>
      </form>
    </PanelCard>
  );
}
