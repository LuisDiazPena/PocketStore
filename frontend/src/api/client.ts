import axios, { AxiosError, type AxiosRequestConfig, type InternalAxiosRequestConfig } from 'axios';
import { sessionHint } from '../lib/sessionHint';
import { useAuthStore } from '../stores/authStore';
import { singleFlight } from './singleFlight';
import type { AuthResponse } from './types';

/** Header required by `POST /api/auth/refresh` as a CSRF guard (§6, D-046). */
export const CSRF_HEADER = { 'X-Requested-With': 'PocketStore' } as const;

const baseConfig: AxiosRequestConfig = { baseURL: '/api', withCredentials: true, timeout: 15000 };

/** Axios instance for API calls: bearer token, single refresh on 401, one retry (§9). */
export const api = axios.create(baseConfig);

// A separate instance avoids running the 401 interceptor on the refresh call itself.
const authApi = axios.create(baseConfig);

/** Endpoints whose 401 means bad credentials or a dead session, never "refresh and retry". */
const NO_RETRY_PATHS = ['/auth/login', '/auth/register', '/auth/register-vendor', '/auth/refresh', '/auth/logout'];

interface RetriableConfig extends InternalAxiosRequestConfig {
  _retried?: boolean;
}

/**
 * Exchanges the `ps_rt` cookie for a new access token. Concurrent callers share one request.
 * @returns The auth response, which is also stored in the auth store.
 */
export const refreshSession = singleFlight(async (): Promise<AuthResponse> => {
  try {
    const { data } = await authApi.post<AuthResponse>('/auth/refresh', null, { headers: CSRF_HEADER });
    useAuthStore.getState().setSession(data.accessToken, data.user);
    return data;
  } catch (error) {
    useAuthStore.getState().clearSession();
    sessionHint.clear();
    throw error;
  }
});

api.interceptors.request.use((config) => {
  const token = useAuthStore.getState().accessToken;
  if (token) config.headers.set('Authorization', `Bearer ${token}`);
  return config;
});

api.interceptors.response.use(undefined, async (error: unknown) => {
  if (!(error instanceof AxiosError) || error.response?.status !== 401 || !error.config) throw error;
  const config = error.config as RetriableConfig;
  const isAuthPath = NO_RETRY_PATHS.some((p) => config.url?.startsWith(p));
  if (config._retried || isAuthPath) throw error;

  config._retried = true;
  // refreshSession clears the session on failure, which makes route guards send the user to login.
  await refreshSession();
  return api(config);
});

/**
 * Calls the auth endpoints that set or clear the refresh cookie.
 * @returns The raw instance without the retry interceptor.
 */
export function authClient() {
  return authApi;
}
