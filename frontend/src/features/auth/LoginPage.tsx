import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { useTranslation } from 'react-i18next';
import { Link, useSearchParams } from 'react-router';
import { authApi } from '../../api/endpoints/auth';
import { Button } from '../../components/ui/Button';
import { TextField } from '../../components/ui/TextField';
import { AuthCard } from './AuthCard';
import { loginSchema, type LoginValues } from './schemas';
import { useAuthForm } from './useAuthForm';

const FIELDS = ['email', 'password'] as const;

/** Sign-in page; merges the guest cart after a successful customer login. */
export function LoginPage() {
  const { t } = useTranslation();
  const [params] = useSearchParams();
  const { register, handleSubmit, setError, formState } = useForm<LoginValues>({ resolver: zodResolver(loginSchema(t)) });
  const { submit, formError } = useAuthForm<LoginValues>(FIELDS);
  const query = params.toString() ? `?${params.toString()}` : '';

  return (
    <AuthCard
      title={t('auth.signInTitle')}
      error={formError}
      footer={
        <>
          <p>
            {t('auth.newCustomer')}{' '}
            <Link to={`/register${query}`} className="text-sky-700 hover:underline">{t('menu.register')}</Link>
          </p>
          <p>
            {t('auth.wantToSell')}{' '}
            <Link to="/sell" className="text-sky-700 hover:underline">{t('menu.sellOnPocketStore')}</Link>
          </p>
        </>
      }
    >
      <form noValidate className="space-y-4" onSubmit={handleSubmit((v) => submit(() => authApi.login(v), setError))}>
        <TextField label={t('auth.email')} type="email" autoComplete="email" error={formState.errors.email?.message} {...register('email')} />
        <TextField label={t('auth.password')} type="password" autoComplete="current-password" error={formState.errors.password?.message} {...register('password')} />
        <Button type="submit" className="w-full" isLoading={formState.isSubmitting}>{t('auth.submitSignIn')}</Button>
      </form>
    </AuthCard>
  );
}
