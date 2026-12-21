import { api } from '../client';
import type {
  CreateProductRequest,
  PagedResult,
  ProductImage,
  ProductImageRequest,
  ProductVariant,
  UpdateProductRequest,
  UpdateVariantRequest,
  VariantRequest,
  VendorDashboard,
  VendorOrderStatus,
  VendorPanelOrder,
  VendorProduct,
  VendorProductSummary,
} from '../types';

const id = encodeURIComponent;

/** Vendor panel endpoints (`/api/vendor`); the API scopes every call to the caller's store (§6). */
export const vendorApi = {
  dashboard: async () => (await api.get<VendorDashboard>('/vendor/dashboard')).data,
  products: async (page: number, pageSize: number) =>
    (await api.get<PagedResult<VendorProductSummary>>('/vendor/products', { params: { page, pageSize } })).data,
  product: async (productId: string) => (await api.get<VendorProduct>(`/vendor/products/${id(productId)}`)).data,
  createProduct: async (body: CreateProductRequest) => (await api.post<VendorProduct>('/vendor/products', body)).data,
  updateProduct: async (productId: string, body: UpdateProductRequest) =>
    (await api.put<VendorProduct>(`/vendor/products/${id(productId)}`, body)).data,
  deleteProduct: async (productId: string) =>
    (await api.delete<{ deleted: boolean }>(`/vendor/products/${id(productId)}`)).data,
  addVariant: async (productId: string, body: VariantRequest) =>
    (await api.post<ProductVariant>(`/vendor/products/${id(productId)}/variants`, body)).data,
  updateVariant: async (variantId: string, body: UpdateVariantRequest) =>
    (await api.put<ProductVariant>(`/vendor/variants/${id(variantId)}`, body)).data,
  updateStock: async (variantId: string, stock: number) =>
    (await api.patch<ProductVariant>(`/vendor/variants/${id(variantId)}/stock`, { stock })).data,
  addImage: async (productId: string, body: ProductImageRequest) =>
    (await api.post<ProductImage>(`/vendor/products/${id(productId)}/images`, body)).data,
  removeImage: async (productId: string, imageId: string) =>
    (await api.delete<VendorProduct>(`/vendor/products/${id(productId)}/images/${id(imageId)}`)).data,
  setMainImage: async (productId: string, imageId: string) =>
    (await api.put<VendorProduct>(`/vendor/products/${id(productId)}/images/${id(imageId)}/main`)).data,
  replaceSpecifications: async (productId: string, specifications: { key: string; value: string }[]) =>
    (await api.put<VendorProduct>(`/vendor/products/${id(productId)}/specifications`, { specifications })).data,
  orders: async (status: VendorOrderStatus | undefined, page: number, pageSize: number) =>
    (await api.get<PagedResult<VendorPanelOrder>>('/vendor/orders', { params: { status, page, pageSize } })).data,
  changeOrderStatus: async (vendorOrderId: string, status: VendorOrderStatus, note: string | null) =>
    (await api.post<VendorPanelOrder>(`/vendor/orders/${id(vendorOrderId)}/status`, { status, note })).data,
};
