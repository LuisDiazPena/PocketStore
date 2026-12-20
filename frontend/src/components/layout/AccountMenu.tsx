import { ChevronDown } from 'lucide-react';
import { useEffect, useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link, useNavigate } from 'react-router';
import { endSession } from '../../features/auth/session';
import { hasRole, useAuthStore } from '../../stores/authStore';

/** Account dropdown with role-specific links (§9). */
export function AccountMenu() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const user = useAuthStore((s) => s.user);
  const [open, setOpen] = useState(false);
  const ref = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!open) return;
    const close = (event: MouseEvent | KeyboardEvent) => {
      if (event instanceof KeyboardEvent ? event.key === 'Escape' : !ref.current?.contains(event.target as Node)) {
        setOpen(false);
      }
    };
    document.addEventListener('mousedown', close);
    document.addEventListener('keydown', close);
    return () => {
      document.removeEventListener('mousedown', close);
      document.removeEventListener('keydown', close);
    };
  }, [open]);

  const signOut = async () => {
    setOpen(false);
    await endSession().catch(() => undefined);
    void navigate('/');
  };

  const links: { to: string; label: string }[] = !user
    ? [
        { to: '/login', label: t('menu.signIn') },
        { to: '/register', label: t('menu.register') },
        { to: '/sell', label: t('menu.sellOnPocketStore') },
      ]
    : [
        ...(hasRole(user, 'Customer')
          ? [
              { to: '/orders', label: t('menu.orders') },
              { to: '/wishlist', label: t('menu.wishlist') },
            ]
          : []),
        ...(hasRole(user, 'Vendor') ? [{ to: '/vendor', label: t('menu.vendorPanel') }] : []),
        ...(hasRole(user, 'Admin') ? [{ to: '/admin', label: t('menu.adminPanel') }] : []),
      ];

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        aria-haspopup="menu"
        aria-expanded={open}
        aria-label={t('header.menu')}
        onClick={() => setOpen((o) => !o)}
        className="rounded px-2 py-1 text-left leading-tight hover:outline hover:outline-1 hover:outline-white"
      >
        <span className="block max-w-40 truncate text-xs text-white/80">
          {user ? t('header.hello', { name: user.firstName }) : t('header.helloGuest')}
        </span>
        <span className="flex items-center gap-1 text-sm font-bold">
          {t('header.account')} <ChevronDown className="size-3" aria-hidden="true" />
        </span>
      </button>
      {open && (
        <div role="menu" className="absolute right-0 z-20 mt-1 w-56 rounded-md bg-white py-2 text-navy-900 shadow-lg">
          {links.map((l) => (
            <Link key={l.to} role="menuitem" to={l.to} onClick={() => setOpen(false)} className="block px-4 py-2 text-sm hover:bg-surface">
              {l.label}
            </Link>
          ))}
          {user && (
            <button type="button" role="menuitem" onClick={() => void signOut()} className="block w-full px-4 py-2 text-left text-sm hover:bg-surface">
              {t('menu.signOut')}
            </button>
          )}
        </div>
      )}
    </div>
  );
}
