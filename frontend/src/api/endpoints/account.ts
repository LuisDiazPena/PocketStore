import { api } from '../client';
import type { Address, AddressRequest } from '../types';

/** Account endpoints (`/api/account`). */
export const accountApi = {
  addresses: async () => (await api.get<Address[]>('/account/addresses')).data,
  createAddress: async (body: AddressRequest) => (await api.post<Address>('/account/addresses', body)).data,
};
