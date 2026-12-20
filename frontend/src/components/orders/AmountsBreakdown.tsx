import { useTranslation } from 'react-i18next';
import type { Amounts } from '../../api/types';

/** Props of {@link AmountsBreakdown}. */
export interface AmountsBreakdownProps {
  amounts: Amounts;
  format: (amount: number) => string;
  totalLabel?: string;
}

function Row({ label, value, className = '' }: { label: string; value: string; className?: string }) {
  return (
    <div className={`flex justify-between gap-4 ${className}`}>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}

/** Subtotal, discount, shipping, tax and total rows (§5 pricing). */
export function AmountsBreakdown({ amounts, format, totalLabel }: AmountsBreakdownProps) {
  const { t } = useTranslation();
  return (
    <dl className="space-y-1 text-sm">
      <Row label={t('amounts.subtotal')} value={format(amounts.subtotal)} />
      {amounts.discount > 0 && <Row label={t('amounts.discount')} value={format(-amounts.discount)} className="text-green-700" />}
      <Row label={t('amounts.shipping')} value={amounts.shipping === 0 ? t('amounts.free') : format(amounts.shipping)} />
      <Row label={t('amounts.tax')} value={format(amounts.tax)} />
      <Row
        label={totalLabel ?? t('amounts.total')}
        value={format(amounts.total)}
        className="border-t border-navy-700/15 pt-2 text-base font-semibold text-red-800"
      />
    </dl>
  );
}
