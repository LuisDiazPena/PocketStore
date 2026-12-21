import { describe, expect, it } from 'vitest';
import type { CategoryNode } from '../api/types';
import { flattenCategories, subtreeIds } from './categories';
import { exclusiveExpiryUtc, startOfDayUtc, toLastDay, toStartDay } from './couponDates';
import { vendorNextStatuses } from './vendorOrderActions';

const node = (id: string, children: CategoryNode[] = []): CategoryNode => ({
  id, name: id, slug: id, parentId: null, sortOrder: 0, children,
});

describe('flattenCategories', () => {
  it('lists parents before children with depth', () => {
    const tree = [node('a', [node('a1', [node('a1x')]), node('a2')]), node('b')];
    expect(flattenCategories(tree).map((f) => `${f.node.id}:${f.depth}`)).toEqual(['a:0', 'a1:1', 'a1x:2', 'a2:1', 'b:0']);
  });

  it('collects a subtree', () => {
    expect([...subtreeIds(node('a', [node('a1', [node('a1x')])]))]).toEqual(['a', 'a1', 'a1x']);
  });
});

describe('vendorNextStatuses', () => {
  it('waits for payment on card orders but lets COD orders start', () => {
    expect(vendorNextStatuses('Pending', 'MockCard')).toEqual(['Cancelled']);
    expect(vendorNextStatuses('Pending', 'CashOnDelivery')).toEqual(['Preparing', 'Cancelled']);
  });

  it('follows the fulfilment chain and ends at Delivered/Cancelled', () => {
    expect(vendorNextStatuses('Paid', 'MockCard')).toEqual(['Preparing', 'Cancelled']);
    expect(vendorNextStatuses('Preparing', 'MockCard')).toEqual(['Shipped', 'Cancelled']);
    expect(vendorNextStatuses('Shipped', 'CashOnDelivery')).toEqual(['Delivered']);
    expect(vendorNextStatuses('Delivered', 'MockCard')).toEqual([]);
    expect(vendorNextStatuses('Cancelled', 'MockCard')).toEqual([]);
  });
});

describe('coupon dates', () => {
  it('maps an inclusive last day to an exclusive expiry and back', () => {
    expect(startOfDayUtc('2026-01-01')).toBe('2026-01-01T00:00:00.000Z');
    expect(exclusiveExpiryUtc('2027-12-31')).toBe('2028-01-01T00:00:00.000Z');
    expect(toLastDay('2028-01-01T00:00:00Z')).toBe('2027-12-31');
    expect(toStartDay('2026-01-01T00:00:00Z')).toBe('2026-01-01');
  });
});
