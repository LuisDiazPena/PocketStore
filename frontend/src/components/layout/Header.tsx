import { ShoppingCart } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { useCartCount } from '../../features/cart/useCart';
import { AccountMenu } from './AccountMenu';
import { DeliverTo } from './DeliverTo';
import { Logo } from './Logo';
import { PreferenceSelectors } from './PreferenceSelectors';
import { SearchBar } from './SearchBar';
import { SubBar } from './SubBar';

/** Dark navy header: logo, deliver-to, search, preferences, account and cart (§9). */
export function Header() {
  const { t } = useTranslation();
  const count = useCartCount();
  return (
    <header className="bg-navy-900 text-white">
      <a href="#main" className="sr-only focus:not-sr-only focus:absolute focus:left-2 focus:top-2 focus:z-50 focus:rounded focus:bg-white focus:px-3 focus:py-2 focus:text-navy-900">
        {t('header.skipToContent')}
      </a>
      <div className="mx-auto flex max-w-7xl flex-wrap items-center gap-x-4 gap-y-2 px-3 py-2">
        <Logo />
        <DeliverTo />
        <div className="order-last w-full sm:order-none sm:w-auto sm:flex-1">
          <SearchBar />
        </div>
        <div className="ml-auto flex items-center gap-2 sm:ml-0">
          <PreferenceSelectors />
          <AccountMenu />
          <Link
            to="/cart"
            aria-label={t('header.cartItems', { count })}
            className="relative flex items-end gap-1 rounded px-2 py-1 hover:outline hover:outline-1 hover:outline-white"
          >
            <ShoppingCart className="size-7" aria-hidden="true" />
            <span className="absolute left-5 top-0 min-w-5 rounded-full bg-accent-400 px-1 text-center text-xs font-bold text-navy-950">
              {count}
            </span>
            <span className="hidden text-sm font-bold sm:inline">{t('header.cart')}</span>
          </Link>
        </div>
      </div>
      <SubBar />
    </header>
  );
}
