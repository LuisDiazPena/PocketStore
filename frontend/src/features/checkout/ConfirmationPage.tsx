import { CheckCircle2 } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { OrderLoader, OrderView } from '../orders/OrderDetailPage';

/** Order confirmation after checkout (`/checkout/confirmation/:id`). */
export function ConfirmationPage() {
  const { t } = useTranslation();
  return (
    <OrderLoader
      render={(order) => (
        <OrderView
          order={order}
          header={
            <section className="rounded-lg border-l-4 border-green-600 bg-white p-5 shadow-sm">
              <h1 className="flex items-center gap-2 text-xl font-semibold text-green-800">
                <CheckCircle2 className="size-6" aria-hidden="true" />
                {order.paymentStatus === 'Paid' ? t('confirmation.titlePaid') : t('confirmation.titlePending')}
              </h1>
              <p className="mt-1 text-sm">
                {t('confirmation.text', { number: order.orderNumber, count: order.vendorOrders.length })}
              </p>
              <div className="mt-3 flex gap-4 text-sm">
                <Link to={`/orders/${order.id}`} className="font-medium text-sky-700 hover:underline">{t('orders.viewDetail')}</Link>
                <Link to="/" className="font-medium text-sky-700 hover:underline">{t('checkout.keepShopping')}</Link>
              </div>
            </section>
          }
        />
      )}
    />
  );
}
