import { describe, expect, it } from 'vitest';
import { addGuestLine, clampQuantity, toMergeItems, type GuestCartLine } from './guestCart';

const snapshot = { productSlug: 'p', productName: 'P', variantLabel: 'M', imageUrl: null, vendorName: 'V', unitPrice: 100 };
const line = (variantId: string, quantity: number): GuestCartLine => ({ variantId, quantity, snapshot });

describe('guest cart', () => {
  it('clamps quantities to 1..99', () => {
    expect(clampQuantity(0)).toBe(1);
    expect(clampQuantity(150)).toBe(99);
    expect(clampQuantity(2.7)).toBe(2);
    expect(clampQuantity(Number.NaN)).toBe(1);
  });

  it('sums quantities for the same variant and caps at 99', () => {
    const lines = addGuestLine(addGuestLine([], line('a', 60)), line('a', 60));
    expect(lines).toHaveLength(1);
    expect(lines[0]?.quantity).toBe(99);
  });

  it('keeps different variants as separate lines', () => {
    expect(addGuestLine([line('a', 1)], line('b', 2))).toHaveLength(2);
  });

  it('builds the merge payload without display data', () => {
    expect(toMergeItems([line('a', 3)])).toEqual([{ variantId: 'a', quantity: 3 }]);
  });
});
