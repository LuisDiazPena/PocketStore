import { useQuery } from '@tanstack/react-query';
import { MapPin } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { accountApi } from '../../api/endpoints/account';
import { queryKeys } from '../../app/queryClient';
import { hasRole, useAuthStore } from '../../stores/authStore';

/** Cosmetic "Deliver to" showing the customer's default address city (§9). */
export function DeliverTo() {
  const { t } = useTranslation();
  const user = useAuthStore((s) => s.user);
  const { data: addresses } = useQuery({
    queryKey: queryKeys.addresses,
    queryFn: accountApi.addresses,
    enabled: hasRole(user, 'Customer'),
  });
  const city = addresses?.find((a) => a.isDefault)?.city ?? addresses?.[0]?.city;
  return (
    <div className="hidden shrink-0 items-end gap-1 leading-tight lg:flex">
      <MapPin className="size-4 text-white/80" aria-hidden="true" />
      <div>
        <span className="block text-xs text-white/70">{t('header.deliverTo')}</span>
        <span className="block max-w-32 truncate text-sm font-bold">{city ?? t('header.deliverToGuest')}</span>
      </div>
    </div>
  );
}
