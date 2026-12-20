import { QueryClient } from '@tanstack/react-query';
import { AxiosError } from 'axios';

/** Shared TanStack Query client; client errors (4xx) are not retried. */
export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 60_000,
      refetchOnWindowFocus: false,
      retry: (count, error) => {
        const status = error instanceof AxiosError ? error.response?.status : undefined;
        return (status === undefined || status >= 500) && count < 2;
      },
    },
  },
});

/** Query keys used across features. */
export const queryKeys = {
  categories: ['categories'] as const,
  publicSettings: ['settings', 'public'] as const,
  addresses: ['account', 'addresses'] as const,
  cart: ['cart'] as const,
  search: (query: string) => ['products', 'search', query] as const,
  product: (slug: string) => ['products', 'detail', slug] as const,
  wishlist: ['wishlist'] as const,
  orders: (page: number) => ['orders', 'mine', page] as const,
  order: (id: string) => ['orders', 'detail', id] as const,
  ordersRoot: ['orders'] as const,
};
