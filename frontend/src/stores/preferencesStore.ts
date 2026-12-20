import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import type { Currency, Language } from '../api/types';

/** Persisted UI preferences (allowed in localStorage by §6). */
export interface PreferencesState {
  language: Language;
  currency: Currency;
  setLanguage: (language: Language) => void;
  setCurrency: (currency: Currency) => void;
}

/** Language and currency preferences. */
export const usePreferencesStore = create<PreferencesState>()(
  persist(
    (set) => ({
      language: 'es',
      currency: 'DOP',
      setLanguage: (language) => set({ language }),
      setCurrency: (currency) => set({ currency }),
    }),
    { name: 'ps_prefs', version: 1 },
  ),
);
