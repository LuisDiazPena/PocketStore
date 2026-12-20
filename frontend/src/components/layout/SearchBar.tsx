import { Search } from 'lucide-react';
import { useState, type FormEvent } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate, useSearchParams } from 'react-router';
import { useCategories } from '../../features/catalog/hooks';

/** Category select + query box; search state lives in the URL (§9). */
export function SearchBar() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const { data: categories = [] } = useCategories();
  const [q, setQ] = useState(params.get('q') ?? '');
  const [categoryId, setCategoryId] = useState(params.get('categoryId') ?? '');

  const submit = (event: FormEvent) => {
    event.preventDefault();
    const next = new URLSearchParams();
    if (q.trim()) next.set('q', q.trim());
    if (categoryId) next.set('categoryId', categoryId);
    void navigate(`/search?${next.toString()}`);
  };

  return (
    <form role="search" onSubmit={submit} className="flex h-10 min-w-0 flex-1 overflow-hidden rounded-md bg-white">
      <label className="sr-only" htmlFor="search-category">
        {t('header.category')}
      </label>
      <select
        id="search-category"
        value={categoryId}
        onChange={(e) => setCategoryId(e.target.value)}
        className="hidden max-w-36 border-r border-navy-700/20 bg-surface px-2 text-xs text-navy-900 sm:block"
      >
        <option value="">{t('header.allCategories')}</option>
        {categories.map((c) => (
          <option key={c.id} value={c.id}>
            {c.name}
          </option>
        ))}
      </select>
      <label className="sr-only" htmlFor="search-q">
        {t('header.searchPlaceholder')}
      </label>
      <input
        id="search-q"
        type="search"
        value={q}
        maxLength={200}
        onChange={(e) => setQ(e.target.value)}
        placeholder={t('header.searchPlaceholder')}
        className="min-w-0 flex-1 px-3 text-sm text-navy-900 outline-none"
      />
      <button type="submit" className="bg-accent-400 px-3 text-navy-950 hover:bg-accent-500" aria-label={t('header.search')}>
        <Search className="size-5" aria-hidden="true" />
      </button>
    </form>
  );
}
