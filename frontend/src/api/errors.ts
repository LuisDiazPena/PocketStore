import { AxiosError } from 'axios';
import type { ProblemDetails } from './types';

/** A normalized API error for display. */
export interface ApiErrorInfo {
  status: number | null;
  message: string | null;
  fieldErrors: Record<string, string>;
}

/**
 * Extracts RFC 7807 data from an unknown error.
 * @param error - Error thrown by axios or anything else.
 * @returns Status, message and first message per camelCase field (D-048).
 */
export function toApiError(error: unknown): ApiErrorInfo {
  if (!(error instanceof AxiosError)) return { status: null, message: null, fieldErrors: {} };
  const problem = (error.response?.data ?? {}) as ProblemDetails;
  const fieldErrors: Record<string, string> = {};
  for (const [field, messages] of Object.entries(problem.errors ?? {})) {
    const first = messages[0];
    if (first) fieldErrors[field.charAt(0).toLowerCase() + field.slice(1)] = first;
  }
  return { status: error.response?.status ?? null, message: problem.detail ?? problem.title ?? null, fieldErrors };
}
