import { useTranslation } from 'react-i18next';
import { MessagePage } from '../../components/ui/MessagePage';

/** Admin panel entry; the CRUD screens and metrics arrive in Phase 7. */
export function AdminArea() {
  const { t } = useTranslation();
  return <MessagePage title={t('panel.adminTitle')} text={t('placeholder.text')} />;
}
