import { useTranslation } from 'react-i18next';
import { MessagePage } from '../components/ui/MessagePage';

/** 404 page. */
export function NotFoundPage() {
  const { t } = useTranslation();
  return <MessagePage title={t('notFound.title')} text={t('notFound.text')} action={{ to: '/', label: t('guards.goHome') }} />;
}

/** Shown on routes whose views are built in a later phase (tracked in PROGRESS.md). */
export function PlaceholderPage() {
  const { t } = useTranslation();
  return <MessagePage title={t('placeholder.title')} text={t('placeholder.text')} action={{ to: '/', label: t('guards.goHome') }} />;
}
