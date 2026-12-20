import { Trash2 } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { Alert } from '../../components/ui/Alert';
import { Spinner } from '../../components/ui/Spinner';
import { MAX_LINE_QUANTITY } from '../../lib/guestCart';
import { useMoney } from '../../lib/useMoney';
import { useGuestCartStore } from '../../stores/guestCartStore';
import { useCartMode, useServerCart, useServerCartMutations } from './useCart';

/** A cart row normalized from either the server or the guest cart. */
interface Row {
  variantId: string;
  productSlug: string;
  productName: string;
  variantLabel: string;
  imageUrl: string | null;
  vendorName: string;
  unitPrice: number;
  quantity: number;
  maxQuantity: number;
  isAvailable: boolean;
}

function QuantitySelect({ row, onChange, label }: { row: Row; onChange: (q: number) => void; label: string }) {
  const options = Array.from({ length: Math.max(1, Math.min(MAX_LINE_QUANTITY, row.maxQuantity)) }, (_, i) => i + 1);
  return (
    <label className="flex items-center gap-2 text-sm">
      <span>{label}</span>
      <select
        value={row.quantity}
        onChange={(e) => onChange(Number(e.target.value))}
        className="rounded-md border border-navy-700/30 bg-surface px-2 py-1"
      >
        {options.map((q) => (
          <option key={q} value={q}>
            {q}
          </option>
        ))}
      </select>
    </label>
  );
}

/** Cart page for the server cart (customers) or the guest cart, with the way into checkout. */
export function CartPage() {
  const { t } = useTranslation();
  const money = useMoney();
  const mode = useCartMode();
  const serverCart = useServerCart();
  const { setQuantity, remove } = useServerCartMutations();
  const guest = useGuestCartStore();

  if (mode === 'server' && serverCart.isPending) return <Spinner label={t('guards.loading')} />;
  if (mode === 'server' && serverCart.isError) return <Alert>{t('cart.loadError')}</Alert>;

  const rows: Row[] =
    mode === 'server'
      ? (serverCart.data?.items ?? []).map((l) => ({ ...l, maxQuantity: l.stock }))
      : mode === 'guest'
        ? guest.lines.map((l) => ({ ...l.snapshot, variantId: l.variantId, quantity: l.quantity, maxQuantity: MAX_LINE_QUANTITY, isAvailable: true }))
        : [];
  const count = rows.reduce((sum, r) => sum + r.quantity, 0);
  // The server subtotal is authoritative; guest prices are display snapshots (D-055).
  const subtotal = serverCart.data && mode === 'server' ? serverCart.data.subtotal : rows.reduce((sum, r) => sum + r.unitPrice * r.quantity, 0);
  const hasUnavailable = rows.some((r) => !r.isAvailable);

  const changeQuantity = (variantId: string, quantity: number) =>
    mode === 'server' ? setQuantity.mutate({ variantId, quantity }) : guest.setQuantity(variantId, quantity);
  const removeLine = (variantId: string) => (mode === 'server' ? remove.mutate(variantId) : guest.remove(variantId));

  return (
    <section className="rounded-lg bg-white p-6 shadow-sm">
      <h1 className="border-b border-navy-700/15 pb-3 text-2xl font-semibold">{t('cart.title')}</h1>
      {mode === 'guest' && rows.length > 0 && (
        <div className="mt-4">
          <Alert tone="info">
            <Link to="/login?returnTo=/cart" className="font-medium underline">
              {t('cart.guestNotice')}
            </Link>
          </Alert>
        </div>
      )}
      {rows.length === 0 ? (
        <p className="py-8 text-navy-700">{t('cart.empty')}</p>
      ) : (
        <ul className="divide-y divide-navy-700/10">
          {rows.map((row) => (
            <li key={row.variantId} className="flex flex-col gap-4 py-4 sm:flex-row">
              {row.imageUrl && (
                <img src={row.imageUrl} alt="" className="size-24 shrink-0 rounded object-cover" loading="lazy" />
              )}
              <div className="flex-1">
                <Link to={`/p/${row.productSlug}`} className="font-medium hover:text-accent-600">
                  {row.productName}
                </Link>
                <p className="text-sm text-navy-700">
                  {row.variantLabel} · {row.vendorName}
                </p>
                {!row.isAvailable && <p className="text-sm font-medium text-red-700">{t('cart.unavailable')}</p>}
                <div className="mt-2 flex flex-wrap items-center gap-4">
                  <QuantitySelect row={row} label={t('cart.quantity')} onChange={(q) => changeQuantity(row.variantId, q)} />
                  <button
                    type="button"
                    onClick={() => removeLine(row.variantId)}
                    className="inline-flex items-center gap-1 text-sm text-sky-700 hover:underline"
                  >
                    <Trash2 className="size-4" aria-hidden="true" />
                    {t('cart.remove')}
                  </button>
                </div>
              </div>
              <p className="font-semibold sm:text-right">{money(row.unitPrice)}</p>
            </li>
          ))}
        </ul>
      )}
      {rows.length > 0 && (
        <div className="flex flex-col items-end gap-3 border-t border-navy-700/15 pt-3">
          <p className="text-lg">
            {t('cart.subtotal', { count })} <span className="font-semibold">{money(subtotal)}</span>
          </p>
          {hasUnavailable && <p className="text-sm text-red-700">{t('cart.removeUnavailable')}</p>}
          <Link
            to={mode === 'server' ? '/checkout' : '/login?returnTo=%2Fcheckout'}
            aria-disabled={hasUnavailable}
            onClick={(e) => hasUnavailable && e.preventDefault()}
            className={`rounded-full border border-accent-600/40 bg-accent-400 px-6 py-2 text-sm font-medium text-navy-950 shadow-sm hover:bg-accent-500 ${hasUnavailable ? 'pointer-events-none opacity-60' : ''}`}
          >
            {t('cart.proceedToCheckout')}
          </Link>
        </div>
      )}
    </section>
  );
}
