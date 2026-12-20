import { AxiosError, AxiosHeaders, type AxiosAdapter, type InternalAxiosRequestConfig } from 'axios';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { useAuthStore } from '../stores/authStore';
import { api, authClient } from './client';
import type { AuthResponse } from './types';

const storage = new Map<string, string>();
vi.stubGlobal('localStorage', {
  getItem: (k: string) => storage.get(k) ?? null,
  setItem: (k: string, v: string) => storage.set(k, v),
  removeItem: (k: string) => storage.delete(k),
});

const user = { id: 'u1', email: 'c@example.com', firstName: 'C', lastName: 'D', roles: ['Customer'], vendorId: null, vendorStatus: null } as const;

function respond(config: InternalAxiosRequestConfig, status: number, data: unknown) {
  const response = { data, status, statusText: String(status), headers: {}, config };
  if (status >= 400) throw new AxiosError('fail', String(status), config, null, response);
  return Promise.resolve(response);
}

describe('api client', () => {
  let refreshCalls: number;
  let refreshSucceeds: boolean;
  let seenAuth: (string | undefined)[];

  beforeEach(() => {
    refreshCalls = 0;
    refreshSucceeds = true;
    seenAuth = [];
    storage.clear();
    storage.set('ps_session_hint', '1');
    useAuthStore.setState({ status: 'authenticated', accessToken: 'expired', user: { ...user, roles: ['Customer'] } });

    const refreshAdapter: AxiosAdapter = async (config) => {
      refreshCalls += 1;
      expect(AxiosHeaders.from(config.headers).get('X-Requested-With')).toBe('PocketStore');
      expect(config.withCredentials).toBe(true);
      await new Promise((r) => setTimeout(r, 5));
      const body: AuthResponse = { accessToken: 'fresh', accessTokenExpiresAt: '', user: { ...user, roles: ['Customer'] } };
      return refreshSucceeds ? respond(config, 200, body) : respond(config, 401, { title: 'Unauthorized' });
    };
    const apiAdapter: AxiosAdapter = (config) => {
      const auth = AxiosHeaders.from(config.headers).get('Authorization');
      seenAuth.push(typeof auth === 'string' ? auth : undefined);
      return auth === 'Bearer fresh' ? respond(config, 200, { ok: true }) : respond(config, 401, {});
    };
    authClient().defaults.adapter = refreshAdapter;
    api.defaults.adapter = apiAdapter;
  });

  it('refreshes once for concurrent 401s and retries each request with the new token', async () => {
    const results = await Promise.all([api.get('/cart'), api.get('/account/addresses'), api.get('/orders')]);

    expect(results.map((r) => r.status)).toEqual([200, 200, 200]);
    expect(refreshCalls).toBe(1);
    expect(useAuthStore.getState().accessToken).toBe('fresh');
    expect(seenAuth.filter((a) => a === 'Bearer fresh')).toHaveLength(3);
  });

  it('clears the session when the refresh fails and does not retry again', async () => {
    refreshSucceeds = false;

    await expect(api.get('/cart')).rejects.toBeInstanceOf(AxiosError);

    expect(refreshCalls).toBe(1);
    expect(seenAuth).toHaveLength(1);
    expect(useAuthStore.getState()).toMatchObject({ status: 'anonymous', accessToken: null, user: null });
    expect(storage.has('ps_session_hint')).toBe(false);
  });

  it('does not refresh on a failed login', async () => {
    authClient().defaults.adapter = (config) => respond(config, 401, {});

    await expect(authClient().post('/auth/login', {})).rejects.toBeInstanceOf(AxiosError);

    expect(refreshCalls).toBe(0);
  });
});
