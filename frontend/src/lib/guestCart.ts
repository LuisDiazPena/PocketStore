import type { GuestCartItemRequest } from '../api/types';

/** Server-side maximum quantity per cart line (D-006). */
export const MAX_LINE_QUANTITY = 99;

/** Display data captured when a guest adds an item; the server recomputes prices on merge. */
export interface GuestCartSnapshot {
  productSlug: string;
  productName: string;
  variantLabel: string;
  imageUrl: string | null;
  vendorName: string;
  unitPrice: number;
}

/** A guest cart line stored in localStorage. */
export interface GuestCartLine {
  variantId: string;
  quantity: number;
  snapshot: GuestCartSnapshot;
}

/**
 * Clamps a quantity into the allowed line range.
 * @param quantity - Requested quantity.
 * @returns An integer between 1 and {@link MAX_LINE_QUANTITY}.
 */
export function clampQuantity(quantity: number): number {
  if (!Number.isFinite(quantity)) return 1;
  return Math.min(MAX_LINE_QUANTITY, Math.max(1, Math.trunc(quantity)));
}

/**
 * Adds a line or sums quantities when the variant is already present.
 * @param lines - Current lines.
 * @param line - Line to add.
 * @returns New lines (input is not mutated).
 */
export function addGuestLine(lines: readonly GuestCartLine[], line: GuestCartLine): GuestCartLine[] {
  const existing = lines.find((l) => l.variantId === line.variantId);
  if (!existing) return [...lines, { ...line, quantity: clampQuantity(line.quantity) }];
  return lines.map((l) =>
    l.variantId === line.variantId
      ? { ...l, snapshot: line.snapshot, quantity: clampQuantity(l.quantity + line.quantity) }
      : l,
  );
}

/**
 * Builds the `POST /api/cart/merge` payload.
 * @param lines - Guest lines.
 * @returns Variant ids with clamped quantities.
 */
export function toMergeItems(lines: readonly GuestCartLine[]): GuestCartItemRequest[] {
  return lines.map((l) => ({ variantId: l.variantId, quantity: clampQuantity(l.quantity) }));
}
