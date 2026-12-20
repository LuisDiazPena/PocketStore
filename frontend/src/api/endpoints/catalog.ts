import { api } from '../client';
import type { CategoryNode, PublicSettings } from '../types';

/** Public catalog endpoints. */
export const catalogApi = {
  categories: async () => (await api.get<CategoryNode[]>('/categories')).data,
  publicSettings: async () => (await api.get<PublicSettings>('/settings/public')).data,
};
