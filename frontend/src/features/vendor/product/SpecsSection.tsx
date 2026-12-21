import { zodResolver } from '@hookform/resolvers/zod';
import { Trash2 } from 'lucide-react';
import { useFieldArray, useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { vendorApi } from '../../../api/endpoints/vendor';
import type { VendorProduct } from '../../../api/types';
import { MutationError } from '../../../components/panel/MutationError';
import { PanelCard } from '../../../components/panel/PanelShell';
import { Button } from '../../../components/ui/Button';
import { TextField } from '../../../components/ui/TextField';
import { useProductMutation } from '../hooks';
import { specsSchema, type SpecsValues } from '../schemas';

/** Edits the specification table; saving replaces all rows at once. */
export function SpecsSection({ product }: { product: VendorProduct }) {
  const { t } = useTranslation();
  const { register, control, handleSubmit, formState, reset } = useForm<SpecsValues>({
    resolver: zodResolver(specsSchema(t)),
    values: { specifications: product.specifications },
  });
  const { fields, append, remove } = useFieldArray({ control, name: 'specifications' });
  const save = useProductMutation(product.id, (v: SpecsValues) => vendorApi.replaceSpecifications(product.id, v.specifications));
  const submit = handleSubmit(async (v) => {
    if (await save.mutateAsync(v).catch(() => null)) reset(v);
  });
  const e = formState.errors.specifications;

  return (
    <PanelCard title={t('product.specifications')}>
      <form onSubmit={(event) => void submit(event)} noValidate className="space-y-3">
        {fields.length === 0 && <p className="text-sm text-navy-700">{t('vendor.noSpecs')}</p>}
        {fields.map((field, index) => (
          <div key={field.id} className="flex items-start gap-2">
            <TextField label={t('vendor.specKey')} className="flex-1" error={e?.[index]?.key?.message} {...register(`specifications.${index}.key`)} />
            <TextField label={t('vendor.specValue')} className="flex-[2]" error={e?.[index]?.value?.message} {...register(`specifications.${index}.value`)} />
            <button type="button" className="mt-7 rounded p-2 text-red-700 hover:bg-red-50" onClick={() => remove(index)} aria-label={t('panel.delete')}>
              <Trash2 className="size-4" aria-hidden="true" />
            </button>
          </div>
        ))}
        {e?.root?.message && <p role="alert" className="text-xs text-red-700">{e.root.message}</p>}
        <MutationError error={save.error} />
        <div className="flex gap-2">
          <Button type="button" variant="secondary" disabled={fields.length >= 30} onClick={() => append({ key: '', value: '' })}>{t('vendor.addSpec')}</Button>
          <Button type="submit" isLoading={formState.isSubmitting} disabled={!formState.isDirty}>{t('panel.save')}</Button>
        </div>
      </form>
    </PanelCard>
  );
}
