import { useTranslation } from 'react-i18next';
import { toApiError } from '../../api/errors';
import { Alert } from '../ui/Alert';

/**
 * Translated error for a failed panel request (server messages are English-only, D-061).
 * Renders nothing while `error` is null.
 */
export function MutationError({ error }: { error: unknown }) {
  const { t } = useTranslation();
  if (!error) return null;
  const { status } = toApiError(error);
  const key =
    status === 409 ? 'panel.errorConflict'
    : status === 404 ? 'panel.errorNotFound'
    : status === 400 ? 'panel.errorInvalid'
    : status === 403 ? 'guards.forbiddenText'
    : status === 429 ? 'auth.tooManyRequests'
    : 'auth.genericError';
  return <Alert>{t(key)}</Alert>;
}
