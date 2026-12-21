import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { adminApi } from '../../api/endpoints/admin';
import type { CategoryNode, CategoryRequest } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { CategorySelect } from '../../components/panel/CategorySelect';
import { MutationError } from '../../components/panel/MutationError';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Spinner } from '../../components/ui/Spinner';
import { TextField } from '../../components/ui/TextField';
import { flattenCategories, subtreeIds } from '../../lib/categories';
import { useCategories } from '../catalog/hooks';
import { useAdminMutation } from './hooks';
import { categorySchema, type CategoryValues } from './schemas';

// Category changes affect the header, sub-bar, search and vendor forms, which all read the public tree.
const AFFECTED = [queryKeys.categories, ['products']];

function CategoryForm({ tree, editing, onDone }: { tree: CategoryNode[]; editing?: CategoryNode; onDone?: () => void }) {
  const { t } = useTranslation();
  const empty: CategoryValues = { name: '', parentId: '', sortOrder: '0' };
  const { register, handleSubmit, formState, reset } = useForm<CategoryValues>({
    resolver: zodResolver(categorySchema(t)),
    defaultValues: editing ? { name: editing.name, parentId: editing.parentId ?? '', sortOrder: String(editing.sortOrder) } : empty,
  });
  const save = useAdminMutation(
    (body: CategoryRequest) => (editing ? adminApi.updateCategory(editing.id, body) : adminApi.createCategory(body)),
    AFFECTED,
  );
  const submit = handleSubmit(async (v) => {
    const ok = await save.mutateAsync({ name: v.name, parentId: v.parentId || null, sortOrder: Number(v.sortOrder) }).catch(() => null);
    if (!ok) return;
    if (editing) onDone?.();
    else reset(empty);
  });
  const e = formState.errors;
  return (
    <form onSubmit={(event) => void submit(event)} noValidate className="grid gap-3 sm:grid-cols-[2fr_2fr_1fr_auto] sm:items-start">
      <TextField label={t('admin.categoryName')} error={e.name?.message} {...register('name')} />
      <CategorySelect label={t('admin.parent')} emptyLabel={t('admin.noParent')} categories={tree}
        excluded={editing ? subtreeIds(editing) : undefined} {...register('parentId')} />
      <TextField label={t('admin.sortOrder')} inputMode="numeric" error={e.sortOrder?.message} {...register('sortOrder')} />
      <div className="flex gap-2 sm:mt-6">
        <Button type="submit" isLoading={formState.isSubmitting}>{editing ? t('panel.save') : t('admin.addCategory')}</Button>
        {onDone && <Button type="button" variant="secondary" onClick={onDone}>{t('address.cancel')}</Button>}
      </div>
      <div className="sm:col-span-4"><MutationError error={save.error} /></div>
    </form>
  );
}

/** Category tree CRUD; only empty categories without subcategories can be deleted (409 otherwise). */
export function AdminCategoriesPage() {
  const { t } = useTranslation();
  const { data: tree, isPending, isError } = useCategories();
  const [editingId, setEditingId] = useState<string | null>(null);
  const remove = useAdminMutation((id: string) => adminApi.deleteCategory(id), AFFECTED);

  if (isPending) return <Spinner label={t('guards.loading')} />;
  if (isError) return <Alert>{t('panel.loadError')}</Alert>;
  return (
    <div className="space-y-4">
      <PanelCard title={t('admin.newCategory')}><CategoryForm tree={tree} /></PanelCard>
      <PanelCard title={t('admin.categoriesTitle')}>
        <MutationError error={remove.error} />
        <ul>
          {flattenCategories(tree).map(({ node, depth }) => (
            <li key={node.id} className="border-t border-navy-700/10 py-2" style={{ paddingLeft: `${depth * 1.5}rem` }}>
              {editingId === node.id ? (
                <CategoryForm tree={tree} editing={node} onDone={() => setEditingId(null)} />
              ) : (
                <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
                  <span><strong>{node.name}</strong> <span className="text-xs text-navy-700">/{node.slug} · #{node.sortOrder}</span></span>
                  <span className="space-x-3">
                    <button type="button" className="text-sky-700 hover:underline" onClick={() => setEditingId(node.id)}>{t('panel.edit')}</button>
                    <button type="button" className="text-red-700 hover:underline disabled:opacity-40" disabled={node.children.length > 0}
                      title={node.children.length > 0 ? t('admin.hasChildren') : undefined}
                      onClick={() => { if (window.confirm(t('admin.deleteCategoryConfirm', { name: node.name }))) remove.mutate(node.id); }}>
                      {t('panel.delete')}
                    </button>
                  </span>
                </div>
              )}
            </li>
          ))}
        </ul>
      </PanelCard>
    </div>
  );
}
