import { QueryClientProvider } from '@tanstack/react-query';
import { useEffect } from 'react';
import { RouterProvider } from 'react-router';
import { restoreSession } from '../features/auth/session';
import { queryClient } from './queryClient';
import { router } from './router';

/** Root component: providers, router and one-time session restore from the refresh cookie. */
export function App() {
  useEffect(() => {
    void restoreSession();
  }, []);

  return (
    <QueryClientProvider client={queryClient}>
      <RouterProvider router={router} />
    </QueryClientProvider>
  );
}
