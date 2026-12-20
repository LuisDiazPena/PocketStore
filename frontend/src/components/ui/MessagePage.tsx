import type { ReactNode } from 'react';
import { Link } from 'react-router';

/** Props of {@link MessagePage}. */
export interface MessagePageProps {
  title: string;
  text: string;
  action?: { to: string; label: string };
  icon?: ReactNode;
}

/** Simple centered page for not found, forbidden, pending and placeholder states. */
export function MessagePage({ title, text, action, icon }: MessagePageProps) {
  return (
    <section className="mx-auto max-w-xl rounded-lg bg-white p-8 text-center shadow-sm">
      {icon && <div className="mb-4 flex justify-center text-accent-600">{icon}</div>}
      <h1 className="text-2xl font-semibold">{title}</h1>
      <p className="mt-2 text-navy-700">{text}</p>
      {action && (
        <Link to={action.to} className="mt-6 inline-block font-medium text-sky-700 underline-offset-2 hover:underline">
          {action.label}
        </Link>
      )}
    </section>
  );
}
