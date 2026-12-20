import { Heart } from 'lucide-react';
import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link, useNavigate } from 'react-router';
import { toApiError } from '../../api/errors';
import type { ProductDetail, ProductVariant } from '../../api/types';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { MAX_LINE_QUANTITY } from '../../lib/guestCart';
import { useMoney } from '../../lib/useMoney';
import { hasRole, useAuthStore } from '../../stores/authStore';
import { useAddToCart } from '../cart/useAddToCart';
import { useCartMode } from '../cart/useCart';
import { useWishlist, useWishlistMutations } from '../wishlist/useWishlist';

const LOW_STOCK = 5;

function WishlistToggle({ productId }: { productId: string }) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const user = useAuthStore((s) => s.user);
  const { data: wishlist } = useWishlist();
  const { add, remove } = useWishlistMutations();
  if (user && !hasRole(user, 'Customer')) return null;
  const saved = wishlist?.some((p) => p.id === productId) ?? false;
  const toggle = () => {
    if (!user) {
      void navigate(`/login?returnTo=${encodeURIComponent(window.location.pathname)}`);
      return;
    }
    (saved ? remove : add).mutate(productId);
  };
  return (
    <Button type="button" variant="ghost" onClick={toggle} isLoading={add.isPending || remove.isPending} aria-pressed={saved} className="w-full">
      <Heart className={`size-4 ${saved ? 'fill-red-600 text-red-600' : ''}`} aria-hidden="true" />
      {saved ? t('product.inWishlist') : t('product.addToWishlist')}
    </Button>
  );
}

/** Buy Box: price, stock, quantity, Add to Cart and Buy Now (§1) for the selected variant. */
export function BuyBox({ product, variant }: { product: ProductDetail; variant: ProductVariant | undefined }) {
  const { t } = useTranslation();
  const money = useMoney();
  const navigate = useNavigate();
  const mode = useCartMode();
  const addToCart = useAddToCart();
  const [quantity, setQuantity] = useState(1);
  const [added, setAdded] = useState(false);

  const stock = variant?.isActive ? variant.stock : 0;
  const maxQuantity = Math.min(stock, MAX_LINE_QUANTITY);
  const qty = Math.min(quantity, Math.max(1, maxQuantity));
  const error = addToCart.error ? toApiError(addToCart.error) : null;

  const add = async (thenCheckout: boolean) => {
    if (!variant) return;
    setAdded(false);
    await addToCart.mutateAsync({ product, variant, quantity: qty });
    if (!thenCheckout) {
      setAdded(true);
      return;
    }
    // Guests sign in first; their cart is merged on login and they land on checkout (§9).
    void navigate(mode === 'server' ? '/checkout' : '/login?returnTo=%2Fcheckout');
  };

  return (
    <aside className="space-y-3 rounded-lg border border-navy-700/15 bg-white p-4 shadow-sm" aria-label={t('product.buyBox')}>
      {variant && <p className="text-2xl font-semibold">{money(variant.price)}</p>}
      <p className="text-xs text-navy-700">{t('product.taxNote')}</p>
      {stock > 0 ? (
        <p className={`font-medium ${stock <= LOW_STOCK ? 'text-accent-600' : 'text-green-700'}`}>
          {stock <= LOW_STOCK ? t('product.lowStock', { count: stock }) : t('product.inStock')}
        </p>
      ) : (
        <p className="font-medium text-red-700">{t('product.outOfStock')}</p>
      )}
      <p className="text-sm">{t('product.soldBy', { vendor: product.vendor.storeName })}</p>
      {mode === 'none' ? (
        <Alert tone="info">{t('product.cannotShop')}</Alert>
      ) : (
        stock > 0 && (
          <>
            <label className="flex items-center gap-2 text-sm">
              <span>{t('cart.quantity')}</span>
              <select value={qty} onChange={(e) => setQuantity(Number(e.target.value))} className="rounded-md border border-navy-700/30 bg-surface px-2 py-1">
                {Array.from({ length: maxQuantity }, (_, i) => i + 1).map((n) => (
                  <option key={n} value={n}>{n}</option>
                ))}
              </select>
            </label>
            <Button type="button" className="w-full" isLoading={addToCart.isPending} onClick={() => void add(false).catch(() => undefined)}>
              {t('product.addToCart')}
            </Button>
            <Button type="button" className="w-full bg-accent-500 hover:bg-accent-600" disabled={addToCart.isPending} onClick={() => void add(true).catch(() => undefined)}>
              {t('product.buyNow')}
            </Button>
          </>
        )
      )}
      {added && (
        <Alert tone="info">
          {t('product.added')} <Link to="/cart" className="font-medium underline">{t('product.goToCart')}</Link>
        </Alert>
      )}
      {error && <Alert>{error.status === 409 ? t('product.notEnoughStock') : (error.message ?? t('auth.genericError'))}</Alert>}
      <WishlistToggle productId={product.id} />
    </aside>
  );
}
