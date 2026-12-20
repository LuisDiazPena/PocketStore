import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import { usePreferencesStore } from '../stores/preferencesStore';
import en from './en.json';
import es from './es.json';

/** Translation resources; `en` mirrors the `es` keys. */
export const resources = { es: { translation: es }, en: { translation: en } } as const;

void i18n.use(initReactI18next).init({
  resources,
  lng: usePreferencesStore.getState().language,
  fallbackLng: 'es',
  interpolation: { escapeValue: false },
});

document.documentElement.lang = i18n.language;
usePreferencesStore.subscribe((state, prev) => {
  if (state.language === prev.language) return;
  void i18n.changeLanguage(state.language);
  document.documentElement.lang = state.language;
});

export default i18n;
