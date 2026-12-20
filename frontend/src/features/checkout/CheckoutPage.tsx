import { useQuery } from '@tanstack/react-query';
import { useState, type FormEvent, type ReactNode } from 'react';
import { useTranslation } from 'react-i18next';
import { Link, useNavigate } from 'react-router';
import { accountApi } from '../../api/endpoints/account';
import { toApiError, type ApiErrorInfo } from '../../api/errors';
import type { CardDetails, PaymentMethod, QuoteRequest } from '../../api/types';
import { queryKeys } from '../../app/queryClient';
import { ProductImage } from '../../components/catalog/ProductImage';
import { AmountsBreakdown } from '../../components/orders/AmountsBreakdown';
import { Alert } from '../../components/ui/Alert';
import { Button } from '../../components/ui/Button';
import { MessagePage } from '../../components/ui/MessagePage';
import { Spinner } from '../../components/ui/Spinner';
import { formatCurrency } from '../../lib/money';
import { useMoney } from '../../lib/useMoney';
import { usePreferencesStore } from '../../stores/preferencesStore';
import { useServerCart } from '../cart/useCart';
import { AddressStep } from './AddressStep';
import { CardForm } from './CardForm';
import { useCouponCheck, usePlaceOrder, useQuote } from './useCheckout';

const CARD_FORM_ID = 'checkout-card';

function Step({ n, title, children }: { n: number; title: string; children: ReactNode }) {
  return (
    <section aria-labelledby={`step-${n}`} className="rounded-lg bg-white p-5 shadow-sm">
      <h2 id={`step-${n}`} className="mb-3 text-lg font-semibold">
        <span className="mr-2 text-accent-600">{n}</span>
        {title}
      </h2>
      {children}
    </section>
  );
}

/** Translates checkout API errors; server messages are English-only, so known cases get UI strings. */
function useErrorText() {
  const { t } = useTranslation();
  return (info: ApiErrorInfo): string => {
    if (info.status === 402) return t('checkout.declined');
    if (info.status === 409) return t('checkout.conflict');
    if (info.status === 429) return t('auth.tooManyRequests');
    if (info.fieldErrors.couponCode) return t('checkout.couponInvalid');
    if (info.fieldErrors.cart) return t('cart.empty');
    return t('auth.genericError');
  };
}

/** Checkout: address, coupon, mock payment and the server-computed breakdown (§5). */
export function CheckoutPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const money = useMoney();
  const errorText = useErrorText();
  const { currency, language } = usePreferencesStore();
  const cart = useServerCart();
  const addresses = useQuery({ queryKey: queryKeys.addresses, queryFn: accountApi.addresses });
  const [chosenAddressId, setChosenAddressId] = useState<string>();
  const [couponInput, setCouponInput] = useState('');
  const [coupon, setCoupon] = useState<string | null>(null);
  const [couponError, setCouponError] = useState<string | null>(null);
  const [checkingCoupon, setCheckingCoupon] = useState(false);
  const [method, setMethod] = useState<PaymentMethod>('MockCard');
  const checkCoupon = useCouponCheck();
  const placeOrder = usePlaceOrder((order) => void navigate(`/checkout/confirmation/${order.id}`, { replace: true }));

  const list = addresses.data ?? [];
  const addressId = list.some((a) => a.id === chosenAddressId)
    ? chosenAddressId
    : (list.find((a) => a.isDefault) ?? list[0])?.id;
  const request: QuoteRequest | null = addressId ? { addressId, couponCode: coupon, currency } : null;
  const quote = useQuote(request, cart.data);

  if (cart.isPending) return <Spinner label={t('guards.loading')} />;
  if (cart.isError) return <Alert>{t('cart.loadError')}</Alert>;
  if (cart.data.items.length === 0) {
    return <MessagePage title={t('checkout.title')} text={t('cart.empty')} action={{ to: '/', label: t('checkout.keepShopping') }} />;
  }

  const applyCoupon = async (event: FormEvent) => {
    event.preventDefault();
    const code = couponInput.trim().toUpperCase();
    if (!addressId || !code) return;
    setCheckingCoupon(true);
    const error = await checkCoupon(addressId, code, currency, cart.data);
    setCheckingCoupon(false);
    setCouponError(error ? errorText(error) : null);
    if (!error) setCoupon(code);
  };

  const submit = (card: CardDetails | null) => {
    if (!request) return;
    placeOrder.mutate({ ...request, paymentMethod: method, card });
  };

  const placeError = placeOrder.error ? toApiError(placeOrder.error) : null;
  const cardServerError = placeError?.fieldErrors['card.number'] ?? placeError?.fieldErrors['card'];
  const quoteError = quote.error ? toApiError(quote.error) : null;
  const formatDisplay = (amount: number) => formatCurrency(amount, quote.data?.currency ?? currency, language);

  return (
    <div className="grid gap-6 lg:grid-cols-[1fr_20rem]">
      <div className="space-y-4">
        <h1 className="text-2xl font-semibold">{t('checkout.title')}</h1>
        <Step n={1} title={t('checkout.addressStep')}>
          <AddressStep selectedId={addressId} onSelect={setChosenAddressId} />
        </Step>
        <Step n={2} title={t('checkout.paymentStep')}>
          <fieldset className="mb-4 flex flex-wrap gap-4 text-sm">
            <legend className="sr-only">{t('checkout.paymentStep')}</legend>
            {(['MockCard', 'CashOnDelivery'] as const).map((m) => (
              <label key={m} className="flex items-center gap-2">
                <input type="radio" name="payment" value={m} checked={method === m} onChange={() => setMethod(m)} className="accent-accent-500" />
                {t(`checkout.method_${m}`)}
              </label>
            ))}
          </fieldset>
          {method === 'MockCard' ? (
            <CardForm id={CARD_FORM_ID} onValid={submit} serverError={cardServerError} />
          ) : (
            <p className="text-sm text-navy-700">{t('checkout.codNote')}</p>
          )}
        </Step>
        <Step n={3} title={t('checkout.reviewStep')}>
          {quoteError && (
            <Alert>
              {errorText(quoteError)} <Link to="/cart" className="font-medium underline">{t('checkout.reviewCart')}</Link>
            </Alert>
          )}
          <ul className="space-y-4">
            {(quote.data?.vendors ?? []).map((v) => (
              <li key={v.vendorId} className="rounded-md border border-navy-700/15 p-3">
                <h3 className="mb-2 text-sm font-semibold">{t('product.soldBy', { vendor: v.vendorName })}</h3>
                <ul className="divide-y divide-navy-700/10">
                  {v.lines.map((l) => (
                    <li key={l.variantId} className="flex gap-3 py-2 text-sm">
                      <ProductImage src={l.imageUrl} alt="" className="size-14 shrink-0 rounded" />
                      <div className="flex-1">
                        <p className="font-medium">{l.productName}</p>
                        <p className="text-navy-700">{l.variantLabel} · {t('checkout.qty', { count: l.quantity })}</p>
                      </div>
                      <p className="font-medium">{money(l.lineTotal)}</p>
                    </li>
                  ))}
                </ul>
                <div className="mt-2 border-t border-navy-700/10 pt-2">
                  <AmountsBreakdown amounts={v.amounts} format={money} totalLabel={t('amounts.vendorTotal')} />
                </div>
              </li>
            ))}
          </ul>
        </Step>
      </div>
      <aside className="h-fit space-y-4 rounded-lg bg-white p-5 shadow-sm lg:sticky lg:top-4" aria-label={t('checkout.summary')}>
        <form onSubmit={(e) => void applyCoupon(e)} className="space-y-1">
          <label htmlFor="coupon" className="text-sm font-semibold">{t('checkout.coupon')}</label>
          <div className="flex gap-2">
            <input id="coupon" value={couponInput} maxLength={32} onChange={(e) => setCouponInput(e.target.value)}
              aria-invalid={couponError ? true : undefined} aria-describedby={couponError ? 'coupon-error' : undefined}
              className="min-w-0 flex-1 rounded-md border border-navy-700/30 px-2 py-1 text-sm uppercase" />
            <Button type="submit" variant="secondary" isLoading={checkingCoupon} disabled={!addressId}>{t('checkout.apply')}</Button>
          </div>
          {couponError && <p id="coupon-error" role="alert" className="text-xs text-red-700">{couponError}</p>}
          {coupon && (
            <p className="flex items-center justify-between text-xs text-green-700">
              {t('checkout.couponApplied', { code: coupon })}
              <button type="button" className="text-sky-700 hover:underline" onClick={() => { setCoupon(null); setCouponInput(''); }}>
                {t('cart.remove')}
              </button>
            </p>
          )}
        </form>
        {quote.isFetching && !quote.data && <Spinner label={t('checkout.calculating')} />}
        {quote.data && (
          <div aria-live="polite">
            <AmountsBreakdown amounts={quote.data.displayAmounts} format={formatDisplay} totalLabel={t('amounts.orderTotal')} />
            {quote.data.currency === 'USD' && (
              <p className="mt-2 text-xs text-navy-700">{t('checkout.settledInDop', { total: formatCurrency(quote.data.amounts.total, 'DOP', language) })}</p>
            )}
          </div>
        )}
        {placeError && !cardServerError && <Alert>{errorText(placeError)}</Alert>}
        <Button
          type={method === 'MockCard' ? 'submit' : 'button'}
          form={method === 'MockCard' ? CARD_FORM_ID : undefined}
          onClick={method === 'CashOnDelivery' ? () => submit(null) : undefined}
          disabled={!quote.data || quote.isFetching}
          isLoading={placeOrder.isPending}
          className="w-full"
        >
          {t('checkout.placeOrder')}
        </Button>
        <p className="text-xs text-navy-700">{t('checkout.disclaimer')}</p>
      </aside>
    </div>
  );
}
