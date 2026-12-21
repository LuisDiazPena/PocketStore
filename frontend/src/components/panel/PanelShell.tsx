import type { ReactNode } from 'react';
import { NavLink, Outlet } from 'react-router';

/** A tab of {@link PanelShell}. */
export interface PanelTab {
  to: string;
  label: string;
  icon: ReactNode;
  end?: boolean;
}

/** Panel frame: heading plus a tab bar of section links; sections render through the outlet. */
export function PanelShell({ title, tabs, navLabel }: { title: string; tabs: PanelTab[]; navLabel: string }) {
  return (
    <section className="mx-auto max-w-6xl space-y-4">
      <h1 className="text-2xl font-semibold">{title}</h1>
      <nav aria-label={navLabel} className="overflow-x-auto">
        <ul className="flex gap-1 border-b border-navy-700/20">
          {tabs.map((tab) => (
            <li key={tab.to}>
              <NavLink
                to={tab.to}
                end={tab.end}
                className={({ isActive }) =>
                  `flex items-center gap-1.5 whitespace-nowrap rounded-t-md px-3 py-2 text-sm font-medium ${
                    isActive ? 'border-b-2 border-accent-500 bg-white text-navy-950' : 'text-navy-700 hover:bg-white/60'
                  }`
                }
              >
                {tab.icon}
                {tab.label}
              </NavLink>
            </li>
          ))}
        </ul>
      </nav>
      <Outlet />
    </section>
  );
}

/** White card with an optional heading used by every panel section. */
export function PanelCard({ title, actions, children }: { title?: string; actions?: ReactNode; children: ReactNode }) {
  return (
    <div className="rounded-lg bg-white p-4 shadow-sm">
      {(title || actions) && (
        <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
          {title && <h2 className="text-lg font-semibold">{title}</h2>}
          {actions}
        </div>
      )}
      {children}
    </div>
  );
}

/** A labelled figure for dashboards and metrics (plain numbers, no charts; scope cut D-068). */
export function StatTile({ label, value }: { label: string; value: string | number }) {
  return (
    <div className="rounded-lg bg-white p-4 shadow-sm">
      <p className="text-sm text-navy-700">{label}</p>
      <p className="mt-1 text-2xl font-semibold tabular-nums">{value}</p>
    </div>
  );
}
