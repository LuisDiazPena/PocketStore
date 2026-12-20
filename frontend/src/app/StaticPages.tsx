import { useTranslation } from 'react-i18next';
import { MessagePage } from '../components/ui/MessagePage';
import { Spinner } from '../components/ui/Spinner';

/** 404 page. */
export function NotFoundPage() {
  const { t } = useTranslation();
  return <MessagePage title={t('notFound.title')} text={t('notFound.text')} action={{ to: '/', label: t('guards.goHome') }} />;
}

/** Shown while the first lazily loaded route module downloads. */
export function RouteFallback() {
  const { t } = useTranslation();
  return <Spinner label={t('guards.loading')} />;
}
