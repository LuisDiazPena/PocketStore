import { Plus } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Link, useSearchParams } from 'react-router';
import { vendorApi } from '../../api/endpoints/vendor';
import { ProductImage } from '../../components/catalog/ProductImage';
import { MutationError } from '../../components/panel/MutationError';
import { PanelCard } from '../../components/panel/PanelShell';
import { Alert } from '../../components/ui/Alert';
import { Pagination } from '../../components/ui/Pagination';
import { Spinner } from '../../components/ui/Spinner';
import { useDop } from '../../lib/useMoney';
import { useProductMutation, useVendorProducts } from './hooks';

/** Vendor product list with create, edit and delete (ordered products are deactivated instead, D-039). */
export function VendorProductsPage() {
  const { t } = useTranslation();
  const money = useDop();
  const [query, setQuery] = useSearchParams();
  const page = Math.max(1, Number(query.get('page')) || 1);
  const { data, isPending, isError } = useVendorProducts(page);
  const remove = useProductMutation('', (id: string) => vendorApi.deleteProduct(id));

  const onDelete = async (id: string, name: string) => {
    if (!window.confirm(t('vendor.deleteConfirm', { name }))) return;
    const result = await remove.mutateAsync(id).catch(() => null);
    if (result && !result.deleted) window.alert(t('vendor.deactivatedInstead'));
  };

  return (
    <PanelCard
      title={t('vendor.productsTitle')}
      actions={
        <Link to="/vendor/products/new" className="inline-flex items-center gap-1 rounded-full bg-accent-400 px-4 py-2 text-sm font-medium text-navy-950 hover:bg-accent-500">
          <Plus className="size-4" aria-hidden="true" />{t('vendor.newProduct')}
        </Link>
      }
    >
      <MutationError error={remove.error} />
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('panel.loadError')}</Alert>}
      {data?.items.length === 0 && <p className="py-6 text-center text-navy-700">{t('vendor.noProducts')}</p>}
      {data && data.items.length > 0 && (
        <div className="overflow-x-auto">
          <table className="w-full min-w-[640px] text-sm">
            <thead>
              <tr className="text-left text-navy-700">
                <th className="py-2" colSpan={2}>{t('vendor.product')}</th>
                <th className="py-2 text-right">{t('vendor.priceFrom')}</th>
                <th className="py-2 text-right">{t('vendor.stock')}</th>
                <th className="py-2 text-right">{t('vendor.variants')}</th>
                <th className="py-2">{t('panel.status')}</th>
                <th className="py-2"><span className="sr-only">{t('panel.actions')}</span></th>
              </tr>
            </thead>
            <tbody>
              {data.items.map((p) => (
                <tr key={p.id} className="border-t border-navy-700/10">
                  <td className="w-14 py-2"><ProductImage src={p.mainImageUrl} alt="" className="size-12 rounded object-contain" /></td>
                  <td className="py-2"><span className="font-medium">{p.name}</span><br /><span className="text-xs text-navy-700">{p.brand}</span></td>
                  <td className="py-2 text-right tabular-nums">{money(p.minPrice)}</td>
                  <td className="py-2 text-right tabular-nums">{p.totalStock}</td>
                  <td className="py-2 text-right tabular-nums">{p.variantCount}</td>
                  <td className="py-2">{p.isActive ? t('panel.active') : t('panel.inactive')}</td>
                  <td className="space-x-3 py-2 text-right whitespace-nowrap">
                    <Link to={`/vendor/products/${p.id}`} className="text-sky-700 hover:underline">{t('panel.edit')}</Link>
                    <button type="button" className="text-red-700 hover:underline" onClick={() => void onDelete(p.id, p.name)}>{t('panel.delete')}</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {data && <Pagination page={data.page} pageSize={data.pageSize} total={data.total} onChange={(p) => setQuery(p > 1 ? { page: String(p) } : {})} />}
    </PanelCard>
  );
}
