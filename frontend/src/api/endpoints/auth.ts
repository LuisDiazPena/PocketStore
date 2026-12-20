import { api, authClient } from '../client';
import type { AuthResponse, CurrentUser, LoginRequest, RegisterRequest, RegisterVendorRequest } from '../types';

/** Auth endpoints (`/api/auth`). */
export const authApi = {
  login: async (body: LoginRequest) => (await authClient().post<AuthResponse>('/auth/login', body)).data,
  register: async (body: RegisterRequest) => (await authClient().post<AuthResponse>('/auth/register', body)).data,
  registerVendor: async (body: RegisterVendorRequest) =>
    (await authClient().post<AuthResponse>('/auth/register-vendor', body)).data,
  logout: async () => {
    await authClient().post('/auth/logout');
  },
  me: async () => (await api.get<CurrentUser>('/auth/me')).data,
};
