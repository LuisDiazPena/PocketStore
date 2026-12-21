import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router';
import { vendorApi } from '../../../api/endpoints/vendor';
import { CategorySelect } from '../../../components/panel/CategorySelect';
import { MutationError } from '../../../components/panel/MutationError';
import { PanelCard } from '../../../components/panel/PanelShell';
import { Button } from '../../../components/ui/Button';
import { TextAreaField, TextField } from '../../../components/ui/TextField';
import { orNull } from '../../../lib/formRules';
import { useCategories } from '../../catalog/hooks';
import { vendorKeys } from '../hooks';
import { newProductSchema, type NewProductValues } from '../schemas';

/** Creates a product with its first variant, then opens the editor for images, specs and more variants. */
export function NewProductForm() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const client = useQueryClient();
  const categories = useCategories().data ?? [];
  const { register, handleSubmit, formState } = useForm<NewProductValues>({
    resolver: zodResolver(newProductSchema(t)),
    defaultValues: {
      categoryId: '', name: '', brand: '', description: '',
      firstVariant: { sku: '', size: '', color: '', model: '', price: '', stock: '0' },
    },
  });
  const create = useMutation({ mutationFn: vendorApi.createProduct });

  const submit = handleSubmit(async (v) => {
    const product = await create.mutateAsync({
      categoryId: v.categoryId,
      name: v.name,
      brand: v.brand,
      description: v.description,
      firstVariant: {
        sku: v.firstVariant.sku.toUpperCase(),
        size: orNull(v.firstVariant.size),
        color: orNull(v.firstVariant.color),
        model: orNull(v.firstVariant.model),
        price: Number(v.firstVariant.price),
        stock: Number(v.firstVariant.stock),
      },
      images: null,
      specifications: null,
    }).catch(() => null);
    if (!product) return;
    client.setQueryData(vendorKeys.product(product.id), product);
    await client.invalidateQueries({ queryKey: vendorKeys.root });
    void navigate(`/vendor/products/${product.id}`, { replace: true });
  });

  const e = formState.errors;
  const fv = e.firstVariant;
  return (
    <PanelCard title={t('vendor.newProduct')}>
      <form onSubmit={(event) => void submit(event)} noValidate className="grid gap-3 sm:grid-cols-2">
        <TextField label={t('vendor.name')} error={e.name?.message} {...register('name')} />
        <TextField label={t('vendor.brand')} error={e.brand?.message} {...register('brand')} />
        <CategorySelect label={t('vendor.category')} emptyLabel={t('vendor.chooseCategory')} categories={categories}
          error={e.categoryId?.message} className="sm:col-span-2" {...register('categoryId')} />
        <TextAreaField label={t('vendor.description')} className="sm:col-span-2" error={e.description?.message} {...register('description')} />
        <h3 className="font-semibold sm:col-span-2">{t('vendor.firstVariant')}</h3>
        <TextField label={t('vendor.sku')} error={fv?.sku?.message} {...register('firstVariant.sku')} />
        <TextField label={t('vendor.priceDop')} inputMode="decimal" error={fv?.price?.message} {...register('firstVariant.price')} />
        <TextField label={t('vendor.size')} error={fv?.size?.message} {...register('firstVariant.size')} />
        <TextField label={t('vendor.color')} error={fv?.color?.message} {...register('firstVariant.color')} />
        <TextField label={t('vendor.model')} error={fv?.model?.message} {...register('firstVariant.model')} />
        <TextField label={t('vendor.stock')} inputMode="numeric" error={fv?.stock?.message} {...register('firstVariant.stock')} />
        <div className="sm:col-span-2"><MutationError error={create.error} /></div>
        <div className="sm:col-span-2"><Button type="submit" isLoading={formState.isSubmitting}>{t('vendor.create')}</Button></div>
      </form>
    </PanelCard>
  );
}
