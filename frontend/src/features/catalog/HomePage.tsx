import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { useCategories } from './hooks';

/** Landing page shell; the hero and deal grids arrive in Phase 6. */
export function HomePage() {
  const { t } = useTranslation();
  const { data: categories = [] } = useCategories();
  return (
    <div className="space-y-6">
      <section className="rounded-lg bg-gradient-to-r from-navy-800 to-navy-700 p-8 text-white shadow-sm">
        <h1 className="text-3xl font-bold">{t('home.title')}</h1>
        <p className="mt-2 text-white/80">{t('home.subtitle')}</p>
      </section>
      <section aria-labelledby="home-categories">
        <h2 id="home-categories" className="mb-3 text-xl font-semibold">{t('home.shopNow')}</h2>
        <ul className="grid gap-4 sm:grid-cols-3">
          {categories.map((c) => (
            <li key={c.id}>
              <Link to={`/search?categoryId=${c.id}`} className="block rounded-lg bg-white p-5 font-medium shadow-sm hover:shadow-md">
                {c.name}
              </Link>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}
