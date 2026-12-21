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
export type ProductSort = 'relevance' | 'price_asc' | 'price_desc' | 'newest' | 'rating';

/** Query of `GET /api/products`; arrays travel as repeated keys. */
export interface ProductSearchParams {
  q?: string;
  categoryId?: string;
  minPrice?: number;
  maxPrice?: number;
  brands: string[];
  vendorIds: string[];
  inStock: boolean;
  /** "N stars and up" (1–4); undefined shows every product. */
  minRating?: number;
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

/** Moderation state of a review. */
export type ReviewStatus = 'Pending' | 'Approved' | 'Rejected';

/** A review as shoppers see it; the author is first name + last-name initial. */
export interface Review {
  id: string;
  productId: string;
  rating: number;
  title: string;
  body: string;
  authorName: string;
  status: ReviewStatus;
  createdAt: string;
}

/** `POST /api/products/{id}/reviews` body. */
export interface CreateReviewRequest {
  rating: number;
  title: string;
  body: string;
}

/** `GET /api/products/{id}/reviews/eligibility`: verified-buyer check. */
export interface ReviewEligibility {
  canReview: boolean;
  hasDeliveredPurchase: boolean;
  existingReviewStatus: ReviewStatus | null;
}

/** A review in the admin moderation queue. */
export interface AdminReview {
  id: string;
  productId: string;
  productName: string;
  productSlug: string;
  authorName: string;
  authorEmail: string;
  rating: number;
  title: string;
  body: string;
  status: ReviewStatus;
  createdAt: string;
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

/** A shipping address snapshot stored on an order. */
export type ShippingAddress = OrderDetail['shippingAddress'];

/** A product row in the vendor panel; prices in DOP. */
export interface VendorProductSummary {
  id: string;
  slug: string;
  name: string;
  brand: string;
  categoryId: string;
  isActive: boolean;
  mainImageUrl: string | null;
  minPrice: number;
  totalStock: number;
  variantCount: number;
}

/** A product as the vendor edits it, including inactive variants. */
export interface VendorProduct {
  id: string;
  slug: string;
  categoryId: string;
  name: string;
  description: string;
  brand: string;
  isActive: boolean;
  images: ProductImage[];
  specifications: { key: string; value: string }[];
  variants: ProductVariant[];
}

/** A new variant (`POST /api/vendor/products/{id}/variants` and the product's first variant). */
export interface VariantRequest {
  sku: string;
  size: string | null;
  color: string | null;
  model: string | null;
  price: number;
  stock: number;
}

/** `PUT /api/vendor/variants/{id}` body; stock has its own endpoint. */
export interface UpdateVariantRequest {
  size: string | null;
  color: string | null;
  model: string | null;
  price: number;
  isActive: boolean;
}

/** `POST /api/vendor/products/{id}/images` body; only allowlisted https hosts (§7). */
export interface ProductImageRequest {
  url: string;
  altText: string;
  isMain: boolean;
}

/** `POST /api/vendor/products` body. */
export interface CreateProductRequest {
  categoryId: string;
  name: string;
  description: string;
  brand: string;
  firstVariant: VariantRequest;
  images: ProductImageRequest[] | null;
  specifications: { key: string; value: string }[] | null;
}

/** `PUT /api/vendor/products/{id}` body. */
export interface UpdateProductRequest {
  categoryId: string;
  name: string;
  description: string;
  brand: string;
  isActive: boolean;
}

/** A vendor sub-order as its vendor sees it; amounts in DOP. */
export interface VendorPanelOrder {
  id: string;
  orderId: string;
  orderNumber: string;
  createdAt: string;
  status: VendorOrderStatus;
  paymentMethod: PaymentMethod;
  amounts: Amounts;
  shippingAddress: ShippingAddress;
  items: VendorOrder['items'];
  history: VendorOrder['history'];
}

/** A count per status name. */
export interface StatusCount {
  status: string;
  count: number;
}

/** `GET /api/vendor/dashboard`. */
export interface VendorDashboard {
  storeName: string;
  vendorStatus: VendorStatus;
  productCount: number;
  activeProductCount: number;
  lowStockVariantCount: number;
  ordersByStatus: StatusCount[];
  revenue: number;
}

/** A vendor as the admin sees it. */
export interface AdminVendor {
  id: string;
  userId: string;
  ownerEmail: string;
  storeName: string;
  slug: string;
  description: string;
  status: VendorStatus;
  createdAt: string;
  approvedAt: string | null;
}

/** `POST/PUT /api/admin/categories` body. */
export interface CategoryRequest {
  name: string;
  parentId: string | null;
  sortOrder: number;
}

/** Coupon discount kinds. */
export type CouponType = 'Percentage' | 'FixedAmount';

/** `POST/PUT /api/admin/coupons` body; dates are UTC, expiry exclusive. */
export interface CouponRequest {
  code: string;
  type: CouponType;
  value: number;
  minOrderAmount: number | null;
  startsAt: string;
  expiresAt: string;
  usageLimit: number | null;
  isActive: boolean;
}

/** A coupon as the admin sees it. */
export interface Coupon extends CouponRequest {
  id: string;
  usedCount: number;
}

/** Store settings (`GET/PUT /api/admin/settings`); same shape as the public settings. */
export type StoreSettings = PublicSettings;

/** `GET /api/admin/metrics`; amounts in DOP. */
export interface AdminMetrics {
  gmv: number;
  orderCount: number;
  ordersByStatus: StatusCount[];
  topProducts: { productId: string; productName: string; unitsSold: number; revenue: number }[];
  pendingVendors: AdminVendor[];
}
