import { useTranslation } from 'react-i18next';
import { adminApi, type VendorAction } from '../../api/endpoints/admin';
import type { AdminVendor } from '../../api/types';
import { MutationError } from '../../components/panel/MutationError';
import { Button } from '../../components/ui/Button';
import { useAdminMutation } from './hooks';

/**
 * Moderation actions allowed from a vendor status (D-016).
 * @param status - Current vendor status.
 */
function actionsFor(status: AdminVendor['status']): VendorAction[] {
  switch (status) {
    case 'Pending':
      return ['approve', 'reject'];
    case 'Approved':
      return ['suspend'];
    case 'Suspended':
      return ['approve'];
    default:
      return [];
  }
}

/** Approve / reject / suspend buttons for one vendor; the vendor's next token carries the new status. */
export function VendorActions({ vendor }: { vendor: AdminVendor }) {
  const { t } = useTranslation();
  const act = useAdminMutation(({ id, action }: { id: string; action: VendorAction }) => adminApi.vendorAction(id, action), [['products']]);
  const run = (action: VendorAction) => {
    if (action !== 'approve' && !window.confirm(t(`admin.confirm_${action}`, { name: vendor.storeName }))) return;
    act.mutate({ id: vendor.id, action });
  };
  return (
    <div className="flex flex-wrap items-center justify-end gap-2">
      {actionsFor(vendor.status).map((action) => (
        <Button key={action} type="button" variant={action === 'approve' ? 'primary' : 'secondary'}
          isLoading={act.isPending && act.variables.action === action} onClick={() => run(action)}>
          {t(`admin.action_${action}`)}
        </Button>
      ))}
      <MutationError error={act.error} />
    </div>
  );
}
