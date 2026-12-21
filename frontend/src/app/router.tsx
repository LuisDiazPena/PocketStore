import { createBrowserRouter } from 'react-router';
import { Layout } from '../components/layout/Layout';
import { RoleOutlet } from '../features/auth/RequireRole';
import { HomePage } from '../features/catalog/HomePage';
import { NotFoundPage, RouteFallback } from './StaticPages';

/**
 * Application routes; everything but the home page is code-split, including the vendor and admin panels, to keep the initial bundle small.
 * `/vendor/*` and `/admin/*` are role-guarded (§9); customer pages require the Customer role.
 */
export const router = createBrowserRouter([
  {
    element: <Layout />,
    hydrateFallbackElement: <RouteFallback />,
    children: [
      { index: true, element: <HomePage /> },
      { path: 'login', lazy: async () => ({ Component: (await import('../features/auth/LoginPage')).LoginPage }) },
      { path: 'register', lazy: async () => ({ Component: (await import('../features/auth/RegisterPage')).RegisterPage }) },
      { path: 'sell', lazy: async () => ({ Component: (await import('../features/auth/VendorApplyPage')).VendorApplyPage }) },
      { path: 'search', lazy: async () => ({ Component: (await import('../features/catalog/SearchPage')).SearchPage }) },
      { path: 'p/:slug', lazy: async () => ({ Component: (await import('../features/catalog/ProductPage')).ProductPage }) },
      { path: 'cart', lazy: async () => ({ Component: (await import('../features/cart/CartPage')).CartPage }) },
      {
        element: <RoleOutlet role="Customer" />,
        children: [
          { path: 'checkout', lazy: async () => ({ Component: (await import('../features/checkout/CheckoutPage')).CheckoutPage }) },
          {
            path: 'checkout/confirmation/:id',
            lazy: async () => ({ Component: (await import('../features/checkout/ConfirmationPage')).ConfirmationPage }),
          },
          { path: 'orders', lazy: async () => ({ Component: (await import('../features/orders/OrdersPage')).OrdersPage }) },
          { path: 'orders/:id', lazy: async () => ({ Component: (await import('../features/orders/OrderDetailPage')).OrderDetailPage }) },
          { path: 'wishlist', lazy: async () => ({ Component: (await import('../features/wishlist/WishlistPage')).WishlistPage }) },
        ],
      },
      {
        element: <RoleOutlet role="Vendor" />,
        children: [{ path: 'vendor/*', lazy: async () => ({ Component: (await import('../features/vendor/VendorArea')).VendorArea }) }],
      },
      {
        element: <RoleOutlet role="Admin" />,
        children: [{ path: 'admin/*', lazy: async () => ({ Component: (await import('../features/admin/AdminArea')).AdminArea }) }],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);
