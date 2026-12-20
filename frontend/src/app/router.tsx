import { createBrowserRouter } from 'react-router';
import { Layout } from '../components/layout/Layout';
import { AdminArea } from '../features/admin/AdminArea';
import { LoginPage } from '../features/auth/LoginPage';
import { RegisterPage } from '../features/auth/RegisterPage';
import { RequireRole } from '../features/auth/RequireRole';
import { VendorApplyPage } from '../features/auth/VendorApplyPage';
import { CartPage } from '../features/cart/CartPage';
import { HomePage } from '../features/catalog/HomePage';
import { VendorArea } from '../features/vendor/VendorArea';
import { NotFoundPage, PlaceholderPage } from './StaticPages';

/** Application routes; `/vendor/*` and `/admin/*` are role-guarded (§9). */
export const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: 'login', element: <LoginPage /> },
      { path: 'register', element: <RegisterPage /> },
      { path: 'sell', element: <VendorApplyPage /> },
      { path: 'cart', element: <CartPage /> },
      { path: 'search', element: <PlaceholderPage /> },
      { path: 'p/:slug', element: <PlaceholderPage /> },
      { path: 'orders/*', element: <RequireRole role="Customer"><PlaceholderPage /></RequireRole> },
      { path: 'wishlist', element: <RequireRole role="Customer"><PlaceholderPage /></RequireRole> },
      { path: 'vendor/*', element: <RequireRole role="Vendor"><VendorArea /></RequireRole> },
      { path: 'admin/*', element: <RequireRole role="Admin"><AdminArea /></RequireRole> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);
