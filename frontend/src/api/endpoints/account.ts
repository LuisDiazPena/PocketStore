import { api } from '../client';
import type { Address } from '../types';

/** Account endpoints (`/api/account`). */
export const accountApi = {
  addresses: async () => (await api.get<Address[]>('/account/addresses')).data,
};
