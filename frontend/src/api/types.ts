/** Role names issued by the API in the `role` claim. */
export type Role = 'Admin' | 'Vendor' | 'Customer';

/** Vendor lifecycle states (D-016). */
export type VendorStatus = 'Pending' | 'Approved' | 'Rejected' | 'Suspended';

/** Supported display currencies; DOP is the store's base currency. */
export type Currency = 'DOP' | 'USD';

/** Supported UI languages. */
export type Language = 'es' | 'en';

/** The signed-in user (`GET /api/auth/me`). */
export interface CurrentUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: Role[];
  vendorId: string | null;
  vendorStatus: VendorStatus | null;
}

/** Response of login, register, register-vendor and refresh; the refresh token travels only as a cookie. */
export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAt: string;
  user: CurrentUser;
}

/** `POST /api/auth/login` body. */
export interface LoginRequest {
  email: string;
  password: string;
}

/** `POST /api/auth/register` body. */
export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

/** `POST /api/auth/register-vendor` body. */
export interface RegisterVendorRequest extends RegisterRequest {
  storeName: string;
  storeDescription: string;
  logoUrl: string | null;
}

/** A node of the category tree (`GET /api/categories`). */
export interface CategoryNode {
  id: string;
  name: string;
  slug: string;
  parentId: string | null;
  sortOrder: number;
  children: CategoryNode[];
}

/** Public store settings (`GET /api/settings/public`); amounts in DOP. */
export interface PublicSettings {
  taxRate: number;
  shippingFeePerVendor: number;
  freeShippingThreshold: number;
  usdToDopRate: number;
}

/** A saved shipping address. */
export interface Address {
  id: string;
  fullName: string;
  phone: string;
  line1: string;
  line2: string | null;
  city: string;
  province: string;
  postalCode: string | null;
  country: string;
  isDefault: boolean;
}

/** A line of the server cart; prices in DOP. */
export interface CartLine {
  variantId: string;
  productId: string;
  productSlug: string;
  productName: string;
  variantLabel: string;
  sku: string;
  imageUrl: string | null;
  vendorId: string;
  vendorName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
  stock: number;
  isAvailable: boolean;
}

/** The server cart (`GET /api/cart`). */
export interface Cart {
  items: CartLine[];
  itemCount: number;
  subtotal: number;
}

/** A guest cart line sent to `POST /api/cart/merge`. */
export interface GuestCartItemRequest {
  variantId: string;
  quantity: number;
}

/** RFC 7807 problem details returned by the API (D-048). */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}
