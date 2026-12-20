import { describe, expect, it, vi } from 'vitest';
import { singleFlight } from './singleFlight';

describe('singleFlight', () => {
  it('shares one call between concurrent callers', async () => {
    let resolve: (v: string) => void = () => undefined;
    const fn = vi.fn(() => new Promise<string>((r) => (resolve = r)));
    const run = singleFlight(fn);

    const all = Promise.all([run(), run(), run()]);
    resolve('token');

    expect(await all).toEqual(['token', 'token', 'token']);
    expect(fn).toHaveBeenCalledTimes(1);
  });

  it('starts a new call after the previous one settles, also after a failure', async () => {
    const fn = vi.fn<() => Promise<string>>().mockRejectedValueOnce(new Error('x')).mockResolvedValueOnce('ok');
    const run = singleFlight(fn);

    await expect(run()).rejects.toThrow('x');
    await expect(run()).resolves.toBe('ok');
    expect(fn).toHaveBeenCalledTimes(2);
  });
});
