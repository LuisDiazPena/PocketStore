import { api } from '../client';
import type { AdminReview, CreateReviewRequest, PagedResult, Review, ReviewEligibility, ReviewStatus } from '../types';

const id = encodeURIComponent;

/** Moderation actions exposed by `/api/admin/reviews/{id}/{action}`. */
export type ReviewAction = 'approve' | 'reject';

/** Product review endpoints (public list, verified-buyer check and creation) and admin moderation. */
export const reviewsApi = {
  list: async (productId: string, page: number, pageSize: number) =>
    (await api.get<PagedResult<Review>>(`/products/${id(productId)}/reviews`, { params: { page, pageSize } })).data,
  eligibility: async (productId: string) =>
    (await api.get<ReviewEligibility>(`/products/${id(productId)}/reviews/eligibility`)).data,
  create: async (productId: string, body: CreateReviewRequest) =>
    (await api.post<Review>(`/products/${id(productId)}/reviews`, body)).data,
  adminList: async (status: ReviewStatus | undefined, page: number, pageSize: number) =>
    (await api.get<PagedResult<AdminReview>>('/admin/reviews', { params: { status, page, pageSize } })).data,
  moderate: async (reviewId: string, action: ReviewAction) =>
    (await api.post<AdminReview>(`/admin/reviews/${id(reviewId)}/${action}`)).data,
};
