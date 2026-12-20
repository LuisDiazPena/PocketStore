import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';

/** Site footer with back-to-top and link columns. */
export function Footer() {
  const { t } = useTranslation();
  return (
    <footer className="mt-12 bg-navy-800 text-white">
      <button
        type="button"
        onClick={() => window.scrollTo({ top: 0, behavior: 'smooth' })}
        className="block w-full bg-navy-700 py-3 text-sm hover:bg-navy-700/80"
      >
        {t('footer.backToTop')}
      </button>
      <div className="mx-auto grid max-w-7xl gap-8 px-6 py-10 text-sm sm:grid-cols-3">
        <div>
          <h2 className="mb-2 font-bold">{t('footer.about')}</h2>
          <p className="text-white/70">{t('footer.aboutText')}</p>
        </div>
        <div>
          <h2 className="mb-2 font-bold">{t('footer.help')}</h2>
          <ul className="space-y-1 text-white/70">
            <li>{t('footer.shipping')}</li>
            <li>{t('footer.returns')}</li>
          </ul>
        </div>
        <div>
          <h2 className="mb-2 font-bold">{t('footer.sell')}</h2>
          <Link to="/sell" className="text-white/70 hover:underline">
            {t('menu.sellOnPocketStore')}
          </Link>
        </div>
      </div>
      <p className="bg-navy-950 py-4 text-center text-xs text-white/60">
        {t('footer.rights', { year: new Date().getFullYear() })}
      </p>
    </footer>
  );
}
