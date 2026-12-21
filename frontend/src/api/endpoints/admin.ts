import { api } from '../client';
import type {
  AdminMetrics,
  AdminVendor,
  CategoryNode,
  CategoryRequest,
  Coupon,
  CouponRequest,
  PagedResult,
  StoreSettings,
  VendorStatus,
} from '../types';

const id = encodeURIComponent;

/** Vendor moderation actions exposed by `/api/admin/vendors/{id}/{action}`. */
export type VendorAction = 'approve' | 'suspend' | 'reject';

/** Admin panel endpoints (`/api/admin`). */
export const adminApi = {
  metrics: async () => (await api.get<AdminMetrics>('/admin/metrics')).data,
  vendors: async (status: VendorStatus | undefined, page: number, pageSize: number) =>
    (await api.get<PagedResult<AdminVendor>>('/admin/vendors', { params: { status, page, pageSize } })).data,
  vendorAction: async (vendorId: string, action: VendorAction) =>
    (await api.post<AdminVendor>(`/admin/vendors/${id(vendorId)}/${action}`)).data,
  createCategory: async (body: CategoryRequest) => (await api.post<CategoryNode>('/admin/categories', body)).data,
  updateCategory: async (categoryId: string, body: CategoryRequest) =>
    (await api.put<CategoryNode>(`/admin/categories/${id(categoryId)}`, body)).data,
  deleteCategory: async (categoryId: string) => {
    await api.delete(`/admin/categories/${id(categoryId)}`);
  },
  coupons: async (page: number, pageSize: number) =>
    (await api.get<PagedResult<Coupon>>('/admin/coupons', { params: { page, pageSize } })).data,
  createCoupon: async (body: CouponRequest) => (await api.post<Coupon>('/admin/coupons', body)).data,
  updateCoupon: async (couponId: string, body: CouponRequest) =>
    (await api.put<Coupon>(`/admin/coupons/${id(couponId)}`, body)).data,
  deleteCoupon: async (couponId: string) => {
    await api.delete(`/admin/coupons/${id(couponId)}`);
  },
  settings: async () => (await api.get<StoreSettings>('/admin/settings')).data,
  updateSettings: async (body: StoreSettings) => (await api.put<StoreSettings>('/admin/settings', body)).data,
};
