import { useTranslation } from 'react-i18next';

/** Two-column table of counts per status. */
export function StatusCountTable({ rows }: { rows: { status: string; count: number }[] }) {
  const { t } = useTranslation();
  if (rows.length === 0) return <p className="text-sm text-navy-700">{t('panel.noData')}</p>;
  return (
    <table className="w-full max-w-md text-sm">
      <thead><tr className="text-left text-navy-700"><th className="py-1">{t('panel.status')}</th><th className="py-1 text-right">{t('panel.count')}</th></tr></thead>
      <tbody>
        {rows.map((r) => (
          <tr key={r.status} className="border-t border-navy-700/10">
            <td className="py-1">{t(`status.${r.status}`, { defaultValue: r.status })}</td>
            <td className="py-1 text-right tabular-nums">{r.count}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
