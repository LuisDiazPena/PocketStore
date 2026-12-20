import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { ProductCard } from '../../components/catalog/ProductCard';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { Spinner } from '../../components/ui/Spinner';
import { useWishlist, useWishlistMutations } from './useWishlist';

/** The customer's wishlist (§1). */
export function WishlistPage() {
  const { t } = useTranslation();
  const { data, isPending, isError } = useWishlist();
  const { remove } = useWishlistMutations();
  return (
    <section className="space-y-4">
      <h1 className="text-2xl font-semibold">{t('wishlist.title')}</h1>
      {isPending && <Spinner label={t('guards.loading')} />}
      {isError && <Alert>{t('wishlist.loadError')}</Alert>}
      {data?.length === 0 && (
        <p className="rounded-lg bg-white p-8 text-center shadow-sm">
          {t('wishlist.empty')} <Link to="/" className="text-sky-700 hover:underline">{t('checkout.keepShopping')}</Link>
        </p>
      )}
      <ul className="grid grid-cols-2 gap-3 md:grid-cols-4">
        {data?.map((p) => (
          <li key={p.id}>
            <ProductCard
              product={p}
              action={
                <Button type="button" variant="secondary" className="w-full" disabled={remove.isPending} onClick={() => remove.mutate(p.id)}>
                  {t('wishlist.remove')}
                </Button>
              }
            />
          </li>
        ))}
      </ul>
    </section>
  );
}
