import { Outlet } from 'react-router';
import { Footer } from './Footer';
import { Header } from './Header';

/** App shell: header, routed content and footer. */
export function Layout() {
  return (
    <div className="flex min-h-dvh flex-col">
      <Header />
      <main id="main" className="mx-auto w-full max-w-7xl flex-1 px-3 py-6">
        <Outlet />
      </main>
      <Footer />
    </div>
  );
}
