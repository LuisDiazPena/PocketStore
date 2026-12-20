import { describe, expect, it } from 'vitest';
import { safeReturnTo } from './useAuthForm';

describe('safeReturnTo', () => {
  it.each([
    ['/cart', '/cart'],
    ['/orders?page=2', '/orders?page=2'],
    [null, null],
    ['https://evil.example', null],
    ['//evil.example', null],
    ['/\\evil.example', null],
  ])('maps %s to %s', (input, expected) => {
    expect(safeReturnTo(input)).toBe(expected);
  });
});
