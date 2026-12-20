import { ChevronLeft, ChevronRight } from 'lucide-react';
import { useTranslation } from 'react-i18next';

/** Props of {@link Pagination}. */
export interface PaginationProps {
  page: number;
  pageSize: number;
  total: number;
  onChange: (page: number) => void;
}

/** Previous/next pager with the current position; hidden when everything fits on one page. */
export function Pagination({ page, pageSize, total, onChange }: PaginationProps) {
  const { t } = useTranslation();
  const pages = Math.max(1, Math.ceil(total / pageSize));
  if (pages <= 1) return null;
  const button =
    'inline-flex items-center gap-1 rounded-md border border-navy-700/25 bg-white px-3 py-1.5 text-sm disabled:cursor-not-allowed disabled:opacity-50';
  return (
    <nav aria-label={t('pagination.label')} className="flex items-center justify-center gap-3 py-4">
      <button type="button" className={button} disabled={page <= 1} onClick={() => onChange(page - 1)}>
        <ChevronLeft className="size-4" aria-hidden="true" />
        {t('pagination.previous')}
      </button>
      <span className="text-sm" aria-current="page">
        {t('pagination.position', { page, pages })}
      </span>
      <button type="button" className={button} disabled={page >= pages} onClick={() => onChange(page + 1)}>
        {t('pagination.next')}
        <ChevronRight className="size-4" aria-hidden="true" />
      </button>
    </nav>
  );
}
