import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { vendorApi } from '../../../api/endpoints/vendor';
import type { VendorProduct } from '../../../api/types';
import { ProductImage } from '../../../components/catalog/ProductImage';
import { MutationError } from '../../../components/panel/MutationError';
import { PanelCard } from '../../../components/panel/PanelShell';
import { Button } from '../../../components/ui/Button';
import { TextField } from '../../../components/ui/TextField';
import { useProductMutation } from '../hooks';
import { imageSchema, type ImageValues } from '../schemas';

/** Maximum images per product (API rule). */
const MAX_IMAGES = 10;

/** Product images by allowlisted URL (§7): add, make main, remove. */
export function ImagesSection({ product }: { product: VendorProduct }) {
  const { t } = useTranslation();
  const empty: ImageValues = { url: '', altText: product.name, isMain: product.images.length === 0 };
  const { register, handleSubmit, formState, reset } = useForm<ImageValues>({ resolver: zodResolver(imageSchema(t)), values: empty });
  const add = useProductMutation(product.id, (v: ImageValues) => vendorApi.addImage(product.id, v));
  const remove = useProductMutation(product.id, (imageId: string) => vendorApi.removeImage(product.id, imageId));
  const makeMain = useProductMutation(product.id, (imageId: string) => vendorApi.setMainImage(product.id, imageId));
  const submit = handleSubmit(async (v) => {
    if (await add.mutateAsync(v).catch(() => null)) reset(empty);
  });
  const e = formState.errors;

  return (
    <PanelCard title={t('vendor.images')}>
      {product.images.length === 0 && <p className="text-sm text-navy-700">{t('vendor.noImages')}</p>}
      <ul className="grid grid-cols-2 gap-3 sm:grid-cols-4">
        {product.images.map((img) => (
          <li key={img.id} className="rounded-md border border-navy-700/15 p-2 text-xs">
            <ProductImage src={img.url} alt={img.altText} className="aspect-square w-full rounded" />
            <div className="mt-2 flex flex-wrap items-center justify-between gap-1">
              {img.isMain ? (
                <span className="rounded bg-accent-300/40 px-1.5 py-0.5 font-semibold">{t('vendor.mainImage')}</span>
              ) : (
                <button type="button" className="text-sky-700 hover:underline" onClick={() => makeMain.mutate(img.id)}>{t('vendor.makeMain')}</button>
              )}
              <button type="button" className="text-red-700 hover:underline" onClick={() => remove.mutate(img.id)}>{t('panel.delete')}</button>
            </div>
          </li>
        ))}
      </ul>
      <MutationError error={remove.error ?? makeMain.error} />
      {product.images.length < MAX_IMAGES && (
        <form onSubmit={(event) => void submit(event)} noValidate className="mt-4 grid gap-3 border-t border-navy-700/10 pt-4 sm:grid-cols-2">
          <TextField label={t('vendor.imageUrl')} hint={t('auth.logoUrlHint')} type="url" error={e.url?.message} {...register('url')} />
          <TextField label={t('vendor.altText')} error={e.altText?.message} {...register('altText')} />
          <label className="flex items-center gap-2 text-sm sm:col-span-2">
            <input type="checkbox" className="accent-accent-500" {...register('isMain')} />
            {t('vendor.makeMain')}
          </label>
          <div className="sm:col-span-2"><MutationError error={add.error} /></div>
          <div className="sm:col-span-2"><Button type="submit" variant="secondary" isLoading={formState.isSubmitting}>{t('vendor.addImage')}</Button></div>
        </form>
      )}
    </PanelCard>
  );
}
