import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router';
import { authApi } from '../../api/endpoints/auth';
import { Button } from '../../components/ui/Button';
import { TextAreaField, TextField } from '../../components/ui/TextField';
import { AuthCard } from './AuthCard';
import { vendorSchema, type VendorValues } from './schemas';
import { useAuthForm } from './useAuthForm';

const FIELDS = ['firstName', 'lastName', 'email', 'password', 'storeName', 'storeDescription', 'logoUrl'] as const;

/** Vendor application: creates the account and a store pending admin approval. */
export function VendorApplyPage() {
  const { t } = useTranslation();
  const { register, handleSubmit, setError, formState } = useForm<VendorValues>({
    resolver: zodResolver(vendorSchema(t)),
    defaultValues: { logoUrl: '' },
  });
  const { submit, formError } = useAuthForm<VendorValues>(FIELDS);
  const errors = formState.errors;

  return (
    <AuthCard
      title={t('auth.vendorTitle')}
      intro={t('auth.vendorIntro')}
      error={formError}
      footer={
        <p>
          {t('auth.haveAccount')}{' '}
          <Link to="/login" className="text-sky-700 hover:underline">{t('menu.signIn')}</Link>
        </p>
      }
    >
      <form
        noValidate
        className="space-y-4"
        onSubmit={handleSubmit(({ confirmPassword: _confirm, logoUrl, ...body }) =>
          submit(() => authApi.registerVendor({ ...body, logoUrl: logoUrl || null }), setError),
        )}
      >
        <div className="grid gap-4 sm:grid-cols-2">
          <TextField label={t('auth.firstName')} autoComplete="given-name" error={errors.firstName?.message} {...register('firstName')} />
          <TextField label={t('auth.lastName')} autoComplete="family-name" error={errors.lastName?.message} {...register('lastName')} />
        </div>
        <TextField label={t('auth.email')} type="email" autoComplete="email" error={errors.email?.message} {...register('email')} />
        <TextField label={t('auth.password')} type="password" autoComplete="new-password" hint={t('auth.passwordHint')} error={errors.password?.message} {...register('password')} />
        <TextField label={t('auth.confirmPassword')} type="password" autoComplete="new-password" error={errors.confirmPassword?.message} {...register('confirmPassword')} />
        <TextField label={t('auth.storeName')} error={errors.storeName?.message} {...register('storeName')} />
        <TextAreaField label={t('auth.storeDescription')} error={errors.storeDescription?.message} {...register('storeDescription')} />
        <TextField label={t('auth.logoUrl')} type="url" hint={t('auth.logoUrlHint')} error={errors.logoUrl?.message} {...register('logoUrl')} />
        <Button type="submit" className="w-full" isLoading={formState.isSubmitting}>{t('auth.submitVendor')}</Button>
      </form>
    </AuthCard>
  );
}
