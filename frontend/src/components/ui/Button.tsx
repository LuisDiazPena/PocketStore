import type { ButtonHTMLAttributes } from 'react';

/** Visual variants of {@link Button}. */
export type ButtonVariant = 'primary' | 'secondary' | 'ghost';

/** Props of {@link Button}. */
export interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant;
  isLoading?: boolean;
}

const VARIANTS: Record<ButtonVariant, string> = {
  primary: 'bg-accent-400 hover:bg-accent-500 text-navy-950 border border-accent-600/40 shadow-sm',
  secondary: 'bg-white hover:bg-surface text-navy-900 border border-navy-700/25 shadow-sm',
  ghost: 'bg-transparent hover:bg-navy-900/5 text-navy-900',
};

/** Themed button; disabled and busy while `isLoading`. */
export function Button({ variant = 'primary', isLoading = false, className = '', disabled, children, ...rest }: ButtonProps) {
  return (
    <button
      {...rest}
      disabled={disabled || isLoading}
      aria-busy={isLoading}
      className={`inline-flex items-center justify-center gap-2 rounded-full px-4 py-2 text-sm font-medium transition disabled:cursor-not-allowed disabled:opacity-60 ${VARIANTS[variant]} ${className}`}
    >
      {children}
    </button>
  );
}
