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

/** Sort keys accepted by `GET /api/products` (D-040). */
export type ProductSort = 'relevance' | 'price_asc' | 'price_desc' | 'newest';

/** Query of `GET /api/products`; arrays travel as repeated keys. */
export interface ProductSearchParams {
  q?: string;
  categoryId?: string;
  minPrice?: number;
  maxPrice?: number;
  brands: string[];
  vendorIds: string[];
  inStock: boolean;
  sort: ProductSort;
  page: number;
  pageSize: number;
}

/** A product card in search results and the wishlist; prices in DOP. */
export interface ProductSummary {
  id: string;
  slug: string;
  name: string;
  brand: string;
  vendorId: string;
  vendorName: string;
  mainImageUrl: string | null;
  minPrice: number;
  inStock: boolean;
  averageRating: number;
  reviewCount: number;
}

/** One option of a search facet. */
export interface FacetValue {
  value: string;
  label: string;
  count: number;
}

/** Facets computed for the current search (D-040). */
export interface SearchFacets {
  brands: FacetValue[];
  vendors: FacetValue[];
  minPrice: number | null;
  maxPrice: number | null;
}

/** A paginated list (§8). */
export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
}

/** Search response: a page of products plus facets. */
export interface ProductSearchResult extends PagedResult<ProductSummary> {
  facets: SearchFacets;
}

/** A product image. */
export interface ProductImage {
  id: string;
  url: string;
  altText: string;
  sortOrder: number;
  isMain: boolean;
}

/** A purchasable variant; price in DOP. */
export interface ProductVariant {
  id: string;
  sku: string;
  size: string | null;
  color: string | null;
  model: string | null;
  label: string;
  price: number;
  stock: number;
  isActive: boolean;
}

/** Product detail (`GET /api/products/{slug}`). */
export interface ProductDetail {
  id: string;
  slug: string;
  name: string;
  description: string;
  brand: string;
  averageRating: number;
  reviewCount: number;
  breadcrumb: { id: string; name: string; slug: string }[];
  vendor: { id: string; storeName: string; slug: string; description: string; logoUrl: string | null };
  images: ProductImage[];
  specifications: { key: string; value: string }[];
  variants: ProductVariant[];
}

/** `POST /api/account/addresses` body. */
export interface AddressRequest {
  fullName: string;
  phone: string;
  line1: string;
  line2: string | null;
  city: string;
  province: string;
  postalCode: string | null;
  country: string | null;
  isDefault: boolean;
}

/** Payment methods of the mock checkout (§5). */
export type PaymentMethod = 'MockCard' | 'CashOnDelivery';

/** Amount breakdown (subtotal − discount + shipping + tax = total). */
export interface Amounts {
  subtotal: number;
  discount: number;
  shipping: number;
  tax: number;
  total: number;
}

/** A vendor group of the checkout quote. */
export interface VendorQuote {
  vendorId: string;
  vendorName: string;
  lines: {
    variantId: string;
    productName: string;
    variantLabel: string;
    imageUrl: string | null;
    unitPrice: number;
    quantity: number;
    lineTotal: number;
  }[];
  amounts: Amounts;
}

/** `POST /api/checkout/quote` response; `amounts` are DOP, `displayAmounts` in the requested currency. */
export interface Quote {
  vendors: VendorQuote[];
  amounts: Amounts;
  displayAmounts: Amounts;
  currency: Currency;
  usdToDopRate: number;
  taxRate: number;
  couponCode: string | null;
}

/** `POST /api/checkout/quote` body. */
export interface QuoteRequest {
  addressId: string;
  couponCode: string | null;
  currency: Currency;
}

/** Mock card details; sent once and never stored by the API (§5). */
export interface CardDetails {
  number: string;
  expiryMonth: number;
  expiryYear: number;
  cvv: string;
  holderName: string;
}

/** `POST /api/checkout/orders` body. */
export interface PlaceOrderRequest extends QuoteRequest {
  paymentMethod: PaymentMethod;
  card: CardDetails | null;
}

/** Parent order status (§5). */
export type OrderStatus = 'Pending' | 'Processing' | 'Completed' | 'Cancelled';

/** Order payment status. */
export type PaymentStatus = 'Pending' | 'Paid' | 'Failed' | 'Refunded';

/** Vendor sub-order status (§5 transitions). */
export type VendorOrderStatus = 'Pending' | 'Paid' | 'Preparing' | 'Shipped' | 'Delivered' | 'Cancelled';

/** A row of `GET /api/orders/mine`. */
export interface OrderSummary {
  id: string;
  orderNumber: string;
  createdAt: string;
  status: OrderStatus;
  paymentStatus: PaymentStatus;
  grandTotal: number;
  displayCurrency: Currency;
  usdToDopRate: number;
  itemCount: number;
}

/** A vendor sub-order with items and its status timeline. */
export interface VendorOrder {
  id: string;
  vendorId: string;
  vendorName: string;
  status: VendorOrderStatus;
  amounts: Amounts;
  items: {
    id: string;
    variantId: string;
    productName: string;
    variantLabel: string;
    sku: string;
    imageUrl: string;
    unitPrice: number;
    quantity: number;
    lineTotal: number;
  }[];
  history: { from: VendorOrderStatus | null; to: VendorOrderStatus; at: string; note: string | null }[];
}

/** Order detail (`GET /api/orders/{id}`, also returned by checkout and cancel). */
export interface OrderDetail {
  id: string;
  orderNumber: string;
  createdAt: string;
  status: OrderStatus;
  paymentMethod: PaymentMethod;
  paymentStatus: PaymentStatus;
  cardBrand: string | null;
  cardLast4: string | null;
  shippingAddress: Omit<Address, 'id' | 'isDefault'>;
  couponCode: string | null;
  amounts: Amounts;
  displayCurrency: Currency;
  usdToDopRate: number;
  taxRate: number;
  vendorOrders: VendorOrder[];
}
