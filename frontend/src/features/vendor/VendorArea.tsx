import { Hourglass } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { MessagePage } from '../../components/ui/MessagePage';
import { useAuthStore } from '../../stores/authStore';

/** Vendor panel entry: non-approved vendors see the pending-approval page (§9); the panel arrives in Phase 7. */
export function VendorArea() {
  const { t } = useTranslation();
  const status = useAuthStore((s) => s.user?.vendorStatus) ?? 'Pending';
  if (status !== 'Approved') {
    return (
      <MessagePage
        icon={<Hourglass className="size-10" aria-hidden="true" />}
        title={t('guards.pendingTitle')}
        text={t('guards.pendingText', { status: t(`guards.status_${status}`) })}
        action={{ to: '/', label: t('guards.goHome') }}
      />
    );
  }
  return <MessagePage title={t('panel.vendorTitle')} text={t('placeholder.text')} />;
}
