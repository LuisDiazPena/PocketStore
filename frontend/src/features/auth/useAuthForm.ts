import { useState } from 'react';
import type { FieldValues, Path, UseFormSetError } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { useNavigate, useSearchParams } from 'react-router';
import { toApiError } from '../../api/errors';
import type { AuthResponse, CurrentUser } from '../../api/types';
import { hasRole } from '../../stores/authStore';
import { startSession } from './session';

/**
 * Accepts only same-app relative paths to prevent open redirects via `returnTo`.
 * @param value - Raw query value.
 * @returns A safe path or null.
 */
export function safeReturnTo(value: string | null): string | null {
  if (!value || !value.startsWith('/') || value.startsWith('//') || value.includes('\\')) return null;
  return value;
}

function homeFor(user: CurrentUser): string {
  if (hasRole(user, 'Admin')) return '/admin';
  if (hasRole(user, 'Vendor')) return '/vendor';
  return '/';
}

/**
 * Shared submit logic for auth forms: starts the session, maps API errors and redirects.
 * @param fieldNames - Form fields that can receive API validation errors.
 * @returns The submit wrapper and the current form-level error.
 */
export function useAuthForm<T extends FieldValues>(fieldNames: readonly Path<T>[]) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const [formError, setFormError] = useState<string | null>(null);

  const submit = async (call: () => Promise<AuthResponse>, setError: UseFormSetError<T>) => {
    setFormError(null);
    try {
      const response = await call();
      await startSession(response);
      void navigate(safeReturnTo(params.get('returnTo')) ?? homeFor(response.user), { replace: true });
    } catch (error) {
      const info = toApiError(error);
      let mapped = false;
      for (const [field, message] of Object.entries(info.fieldErrors)) {
        const name = fieldNames.find((f) => f === field);
        if (name) {
          setError(name, { message });
          mapped = true;
        }
      }
      if (info.status === 401) setFormError(t('auth.invalidCredentials'));
      else if (info.status === 429) setFormError(t('auth.tooManyRequests'));
      else if (!mapped) setFormError(info.message ?? t('auth.genericError'));
    }
  };

  return { submit, formError };
}
