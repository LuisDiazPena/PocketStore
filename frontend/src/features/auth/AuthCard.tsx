import type { ReactNode } from 'react';
import { Alert } from '../../components/ui/Alert';

/** Centered white card used by the sign-in, register and vendor pages. */
export function AuthCard({ title, intro, error, children, footer }: {
  title: string;
  intro?: string;
  error: string | null;
  children: ReactNode;
  footer: ReactNode;
}) {
  return (
    <div className="mx-auto w-full max-w-md">
      <section className="rounded-lg border border-navy-700/15 bg-white p-6 shadow-sm">
        <h1 className="mb-2 text-2xl font-semibold">{title}</h1>
        {intro && <p className="mb-4 text-sm text-navy-700">{intro}</p>}
        {error && (
          <div className="mb-4">
            <Alert>{error}</Alert>
          </div>
        )}
        {children}
      </section>
      <div className="mt-4 space-y-2 text-center text-sm">{footer}</div>
    </div>
  );
}
