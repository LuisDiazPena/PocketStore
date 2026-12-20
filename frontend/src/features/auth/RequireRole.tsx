import { ShieldAlert } from 'lucide-react';
import type { ReactNode } from 'react';
import { useTranslation } from 'react-i18next';
import { Navigate, Outlet, useLocation } from 'react-router';
import type { Role } from '../../api/types';
import { MessagePage } from '../../components/ui/MessagePage';
import { Spinner } from '../../components/ui/Spinner';
import { hasRole, useAuthStore } from '../../stores/authStore';

/**
 * Route guard: waits for session restore, sends guests to login with `returnTo`,
 * and shows "access denied" to signed-in users without the role (§9). The API enforces the same rules.
 */
export function RequireRole({ role, children }: { role: Role; children: ReactNode }) {
  const { t } = useTranslation();
  const location = useLocation();
  const { status, user } = useAuthStore();

  if (status === 'unknown') return <Spinner label={t('guards.loading')} />;
  if (status === 'anonymous') {
    const returnTo = encodeURIComponent(location.pathname + location.search);
    return <Navigate to={`/login?returnTo=${returnTo}`} replace />;
  }
  if (!hasRole(user, role)) {
    return (
      <MessagePage
        icon={<ShieldAlert className="size-10" aria-hidden="true" />}
        title={t('guards.forbiddenTitle')}
        text={t('guards.forbiddenText')}
        action={{ to: '/', label: t('guards.goHome') }}
      />
    );
  }
  return children;
}

/** Layout route that applies {@link RequireRole} to all of its child routes (used for lazy pages). */
export function RoleOutlet({ role }: { role: Role }) {
  return (
    <RequireRole role={role}>
      <Outlet />
    </RequireRole>
  );
}
