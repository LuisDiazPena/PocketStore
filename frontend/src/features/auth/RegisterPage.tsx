import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { Link, useSearchParams } from 'react-router';
import { authApi } from '../../api/endpoints/auth';
import { Button } from '../../components/ui/Button';
import { TextField } from '../../components/ui/TextField';
import { AuthCard } from './AuthCard';
import { registerSchema, type RegisterValues } from './schemas';
import { useAuthForm } from './useAuthForm';

const FIELDS = ['firstName', 'lastName', 'email', 'password'] as const;

/** Customer registration page. */
export function RegisterPage() {
  const { t } = useTranslation();
  const [params] = useSearchParams();
  const { register, handleSubmit, setError, formState } = useForm<RegisterValues>({ resolver: zodResolver(registerSchema(t)) });
  const { submit, formError } = useAuthForm<RegisterValues>(FIELDS);
  const errors = formState.errors;
  const query = params.toString() ? `?${params.toString()}` : '';

  return (
    <AuthCard
      title={t('auth.registerTitle')}
      error={formError}
      footer={
        <p>
          {t('auth.haveAccount')}{' '}
          <Link to={`/login${query}`} className="text-sky-700 hover:underline">{t('menu.signIn')}</Link>
        </p>
      }
    >
      <form
        noValidate
        className="space-y-4"
        onSubmit={handleSubmit(({ confirmPassword: _confirm, ...body }) => submit(() => authApi.register(body), setError))}
      >
        <div className="grid gap-4 sm:grid-cols-2">
          <TextField label={t('auth.firstName')} autoComplete="given-name" error={errors.firstName?.message} {...register('firstName')} />
          <TextField label={t('auth.lastName')} autoComplete="family-name" error={errors.lastName?.message} {...register('lastName')} />
        </div>
        <TextField label={t('auth.email')} type="email" autoComplete="email" error={errors.email?.message} {...register('email')} />
        <TextField label={t('auth.password')} type="password" autoComplete="new-password" hint={t('auth.passwordHint')} error={errors.password?.message} {...register('password')} />
        <TextField label={t('auth.confirmPassword')} type="password" autoComplete="new-password" error={errors.confirmPassword?.message} {...register('confirmPassword')} />
        <Button type="submit" className="w-full" isLoading={formState.isSubmitting}>{t('auth.submitRegister')}</Button>
      </form>
    </AuthCard>
  );
}
