import { useTranslation } from 'react-i18next';
import { Link, useParams } from 'react-router';
import { toApiError } from '../../api/errors';
import { Alert } from '../../components/ui/Alert';
import { Spinner } from '../../components/ui/Spinner';
import { useVendorProduct } from './hooks';
import { ImagesSection } from './product/ImagesSection';
import { NewProductForm } from './product/NewProductForm';
import { ProductDetailsForm } from './product/ProductDetailsForm';
import { SpecsSection } from './product/SpecsSection';
import { VariantsSection } from './product/VariantsSection';

/** `/vendor/products/new` creates a product; `/vendor/products/:id` edits one of the caller's products. */
export function ProductEditorPage() {
  const { t } = useTranslation();
  const { id = '' } = useParams();
  const isNew = id === 'new';
  const { data, isPending, isError, error } = useVendorProduct(isNew ? '' : id);

  return (
    <div className="space-y-4">
      <Link to="/vendor/products" className="text-sm text-sky-700 hover:underline">← {t('vendor.backToProducts')}</Link>
      {isNew ? (
        <NewProductForm />
      ) : isPending ? (
        <Spinner label={t('guards.loading')} />
      ) : isError ? (
        <Alert>{toApiError(error).status === 404 ? t('panel.errorNotFound') : t('panel.loadError')}</Alert>
      ) : (
        <>
          <ProductDetailsForm product={data} />
          <VariantsSection product={data} />
          <ImagesSection product={data} />
          <SpecsSection product={data} />
        </>
      )}
    </div>
  );
}
