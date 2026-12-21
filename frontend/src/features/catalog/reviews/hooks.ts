import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { reviewsApi } from '../../../api/endpoints/reviews';
import type { CreateReviewRequest } from '../../../api/types';
import { hasRole, useAuthStore } from '../../../stores/authStore';

/** Reviews shown per page on the PDP. */
export const REVIEWS_PAGE_SIZE = 5;

/** Query keys of product reviews. */
export const reviewKeys = {
  product: (productId: string) => ['reviews', productId] as const,
  list: (productId: string, page: number) => ['reviews', productId, 'list', page] as const,
  eligibility: (productId: string) => ['reviews', productId, 'eligibility'] as const,
};

/**
 * Approved reviews of a product, newest first.
 * @param productId - Product id.
 * @param page - 1-based page.
 */
export function useProductReviews(productId: string, page: number) {
  return useQuery({
    queryKey: reviewKeys.list(productId, page),
    queryFn: () => reviewsApi.list(productId, page, REVIEWS_PAGE_SIZE),
    placeholderData: keepPreviousData,
  });
}

/**
 * Verified-buyer check; only customers can review, so it is disabled for everyone else.
 * @param productId - Product id.
 */
export function useReviewEligibility(productId: string) {
  const enabled = useAuthStore((s) => hasRole(s.user, 'Customer'));
  return useQuery({ queryKey: reviewKeys.eligibility(productId), queryFn: () => reviewsApi.eligibility(productId), enabled });
}

/**
 * Creates the caller's review and refreshes the eligibility afterwards.
 * @param productId - Product id.
 */
export function useCreateReview(productId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: (body: CreateReviewRequest) => reviewsApi.create(productId, body),
    onSuccess: () => client.invalidateQueries({ queryKey: reviewKeys.product(productId) }),
  });
}
