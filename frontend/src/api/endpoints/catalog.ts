import { toApiQuery } from '../../lib/searchParams';
import { api } from '../client';
import type { CategoryNode, ProductDetail, ProductSearchParams, ProductSearchResult, PublicSettings } from '../types';

/** Public catalog endpoints. */
export const catalogApi = {
  categories: async () => (await api.get<CategoryNode[]>('/categories')).data,
  publicSettings: async () => (await api.get<PublicSettings>('/settings/public')).data,
  search: async (params: ProductSearchParams) =>
    (await api.get<ProductSearchResult>('/products', { params: toApiQuery(params) })).data,
  product: async (slug: string) => (await api.get<ProductDetail>(`/products/${encodeURIComponent(slug)}`)).data,
};
