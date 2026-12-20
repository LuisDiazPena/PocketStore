import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { addGuestLine, clampQuantity, type GuestCartLine } from '../lib/guestCart';

/** Guest cart persisted in localStorage until it is merged on login (§9). */
export interface GuestCartState {
  lines: GuestCartLine[];
  add: (line: GuestCartLine) => void;
  setQuantity: (variantId: string, quantity: number) => void;
  remove: (variantId: string) => void;
  clear: () => void;
}

/** Guest cart store. */
export const useGuestCartStore = create<GuestCartState>()(
  persist(
    (set) => ({
      lines: [],
      add: (line) => set((s) => ({ lines: addGuestLine(s.lines, line) })),
      setQuantity: (variantId, quantity) =>
        set((s) => ({
          lines: s.lines.map((l) => (l.variantId === variantId ? { ...l, quantity: clampQuantity(quantity) } : l)),
        })),
      remove: (variantId) => set((s) => ({ lines: s.lines.filter((l) => l.variantId !== variantId) })),
      clear: () => set({ lines: [] }),
    }),
    { name: 'ps_guest_cart', version: 1 },
  ),
);
