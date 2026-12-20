import { useTranslation } from 'react-i18next';
import type { Currency, Language } from '../../api/types';
import { usePreferencesStore } from '../../stores/preferencesStore';

const selectClass = 'rounded bg-navy-800 px-1 py-1 text-sm font-semibold text-white hover:outline hover:outline-1 hover:outline-white';

/** ES/EN and DOP/USD selectors persisted in preferences. */
export function PreferenceSelectors() {
  const { t } = useTranslation();
  const { language, currency, setLanguage, setCurrency } = usePreferencesStore();
  return (
    <div className="flex items-center gap-1">
      <label className="sr-only" htmlFor="pref-language">
        {t('header.language')}
      </label>
      <select id="pref-language" value={language} onChange={(e) => setLanguage(e.target.value as Language)} className={selectClass}>
        <option value="es">ES</option>
        <option value="en">EN</option>
      </select>
      <label className="sr-only" htmlFor="pref-currency">
        {t('header.currency')}
      </label>
      <select id="pref-currency" value={currency} onChange={(e) => setCurrency(e.target.value as Currency)} className={selectClass}>
        <option value="DOP">RD$ DOP</option>
        <option value="USD">$ USD</option>
      </select>
    </div>
  );
}
