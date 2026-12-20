import { Link } from 'react-router';

/** PocketStore wordmark with its own pocket mark (no third-party assets, §9). */
export function Logo() {
  return (
    <Link to="/" className="flex shrink-0 items-center gap-2 rounded px-1 py-1 text-white" aria-label="PocketStore">
      <svg viewBox="0 0 32 32" className="size-8" aria-hidden="true">
        <rect width="32" height="32" rx="7" fill="#1d2638" />
        <path d="M9 11h14l-1.6 11.2a2 2 0 0 1-2 1.8h-6.8a2 2 0 0 1-2-1.8z" fill="#f59e0b" />
        <path d="M12.5 11a3.5 3.5 0 0 1 7 0" fill="none" stroke="#f59e0b" strokeWidth="2" />
      </svg>
      <span className="text-xl font-bold tracking-tight">
        Pocket<span className="text-accent-400">Store</span>
      </span>
    </Link>
  );
}
