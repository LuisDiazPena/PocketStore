# PocketStore — Technical Specification

## §1 Scope
Multi-vendor marketplace. Roles: `Admin`, `Vendor`, `Customer`.
- Identity: register as Customer or apply as Vendor, login, JWT + refresh, profile, address book.
- Catalog: hierarchical categories, search with category filter, sidebar filters (price, brand, vendor, availability; rating in Phase 9), sorting, pagination.
- PDP: gallery, variants, vendor info, specs, Buy Box (qty, stock, Add to Cart, Buy Now).
- Cart: guest (localStorage) merged into server cart on login.
- Checkout: address, admin coupon, mock payment (card / cash on delivery), full breakdown.
- Orders: parent `Order` split into `VendorOrder`s with independent statuses; history and tracking; wishlist.
- Vendor panel: own products/variants/stock, own VendorOrder status updates, dashboard.
- Admin panel: vendor approve/suspend, category tree CRUD, coupons, store settings, metrics.
- Deferred (Phase 9, optional): reviews/ratings + moderation. Until then, ratings stay at defaults (`AverageRating = 0`, `ReviewCount = 0`) and the UI shows "No reviews yet".
- UI languages ES/EN (UI strings only; product content is single-language). Currencies DOP (`RD$`) / USD (`$`).

## §2 Stack and allowed packages (pin latest stable compatible versions)
Backend: .NET 10 Web API, EF Core 10 SQL Server (+ Design/Tools), ASP.NET Core Identity (EF stores, Guid keys), JwtBearer, `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore` (UI in Development only), FluentValidation (+ DI extensions).
Tests: xUnit, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.MsSql`.
Frontend: Vite, React 19, TypeScript, React Router 7, TanStack Query 5, Zustand 5, axios, i18next + react-i18next, react-hook-form + zod + @hookform/resolvers, Tailwind CSS v4 (`@tailwindcss/vite`), lucide-react. Optional: vitest + @testing-library/react.

## §3 Repository layout
```
/CLAUDE.md  /docker-compose.yml  /.env.example  /README.md
/docs/{SPEC.md, PROGRESS.md, DECISIONS.md}
/backend/
  PocketStore.slnx  Directory.Build.props  Directory.Packages.props  PocketStore.http
  src/PocketStore.Domain/          Entities, Enums, ValueObjects, Services (pure), Exceptions
  src/PocketStore.Application/     DTOs, Interfaces (repos, IUnitOfWork, IImageStorageService, IJwtService, IClock), Services, Validators, Mapping
  src/PocketStore.Infrastructure/  Persistence (DbContext, Configurations, Migrations, Repositories, UnitOfWork, Interceptors, Seed), Identity, Services
  src/PocketStore.WebApi/          Controllers, Middleware, Extensions, Program.cs
  tests/PocketStore.Domain.Tests/  tests/PocketStore.IntegrationTests/
/frontend/src/
  app/ (router, providers)  api/ (client, endpoints, types)  stores/  i18n/{es,en}.json  lib/ (money, format)
  components/{layout,ui}/  features/{auth,catalog,product,cart,checkout,orders,wishlist,vendor,admin}/
```
Dependencies: Domain ← Application ← Infrastructure. WebApi references Application and uses Infrastructure only as the composition root.

## §4 Domain model
All entities: `Guid Id`, `CreatedAt`, `UpdatedAt` (UTC, set by a SaveChanges interceptor). Rich entities: private setters; state changes only through methods that enforce rules. All money is `decimal(18,2)`, in DOP.

- **ApplicationUser** (Identity): FirstName, LastName. 1:N Addresses, 0..1 Vendor.
- **RefreshToken**: UserId, TokenHash (SHA-256), FamilyId, ExpiresAt, RevokedAt?, ReplacedByHash?, CreatedByIp.
- **Address**: UserId, FullName, Phone, Line1, Line2?, City, Province, PostalCode?, Country (default "DO"), IsDefault (max one per user).
- **Vendor**: UserId (1:1), StoreName, Slug (unique), Description, LogoUrl?, Status `Pending|Approved|Suspended|Rejected`, ApprovedAt?.
- **Category**: Name, Slug (unique), ParentId? (self-reference, max depth 3), SortOrder.
- **Product**: VendorId, CategoryId, Name, Slug (unique), Description, Brand, IsActive, AverageRating `decimal(3,2)` = 0, ReviewCount = 0. 1:N ProductImage (Url, AltText, SortOrder, IsMain), ProductSpecification (Key, Value), ProductVariant.
- **ProductVariant**: ProductId, Sku (unique), Size?, Color?, Model?, Price, Stock (≥0), IsActive, RowVersion. Every product has ≥1 variant; stock and price live only on variants.
- **Cart** (UserId unique) → **CartItem** (VariantId, Quantity; unique per cart+variant).
- **WishlistItem**: UserId, ProductId (unique pair).
- **Coupon**: Code (unique, uppercase), Type `Percentage|FixedAmount`, Value, MinOrderAmount?, StartsAt, ExpiresAt, UsageLimit?, UsedCount, IsActive. Admin-created only. **CouponRedemption**: CouponId, OrderId, UserId.
- **StoreSettings** (singleton Id): TaxRate (0.18), ShippingFeePerVendor (250.00), FreeShippingThreshold (3000.00), UsdToDopRate (seeded, admin-editable), RowVersion.
- **Order**: OrderNumber (`PS-YYYYMMDD-XXXXXX`, unique), CustomerId, Status `Pending|Processing|Completed|Cancelled` (derived), PaymentMethod `MockCard|CashOnDelivery`, PaymentStatus `Pending|Paid|Failed|Refunded`, CardLast4?, CardBrand?, ShippingAddress (owned snapshot), CouponCode?, Subtotal, DiscountTotal, ShippingTotal, TaxTotal, GrandTotal, TaxRateSnapshot, UsdToDopRateSnapshot, DisplayCurrency `DOP|USD`, IdempotencyKey (unique per customer).
- **VendorOrder**: OrderId, VendorId, Status `Pending|Paid|Preparing|Shipped|Delivered|Cancelled`, Subtotal, DiscountAllocated, Shipping, Tax, Total. 1:N OrderItem, VendorOrderStatusChange (From, To, ChangedByUserId, At, Note?).
- **OrderItem**: VendorOrderId, VariantId, ProductNameSnapshot, VariantLabelSnapshot, SkuSnapshot, ImageUrlSnapshot, UnitPrice, Quantity, LineTotal.
- **Review** (table created now, used in Phase 9): ProductId, UserId, OrderItemId, Rating 1–5, Title, Body, Status `Pending|Approved|Rejected`. Unique (UserId, ProductId).

Delete behavior: `Restrict` for anything referenced by orders. Products and variants are deactivated, never hard-deleted once they've been ordered.

## §5 Business rules
**Pricing** (pure domain service `OrderPricingCalculator`; the server always recomputes and never trusts client amounts):
1. `LineTotal = Round(UnitPrice × Qty)`. Rounding is always `Math.Round(x, 2, MidpointRounding.ToEven)`.
2. Vendor subtotal = Σ lines of that vendor. Order subtotal = Σ vendor subtotals.
3. Discount: Percentage → `Round(Subtotal × Value/100)`; Fixed → `min(Value, Subtotal)`. Allocate to vendors in proportion to their subtotals; the rounding remainder goes to the vendor with the largest subtotal, so the parts always add up to the total.
4. Shipping per vendor = `ShippingFeePerVendor`, or 0 if that vendor's subtotal (before discount) ≥ `FreeShippingThreshold`.
5. Tax per vendor = `Round((VendorSubtotal − DiscountAllocated) × TaxRate)`. Shipping is not taxed. Displayed prices exclude tax.
6. Vendor total = subtotal − discount + shipping + tax. Order amounts = Σ vendor amounts.
7. USD display = `Round(DOP / UsdToDopRate)`. All charges are settled in DOP. Snapshot the rate and tax rate on the order.

**Coupon validity**: active, `StartsAt ≤ now < ExpiresAt`, `UsedCount < UsageLimit` (if set), subtotal ≥ MinOrderAmount (if set). One coupon per order.

**Checkout transaction** (`POST /api/checkout/orders`, `Idempotency-Key` header required; a repeated key returns the existing order):
Inside one transaction wrapped in the EF execution strategy (retry-on-failure is enabled):
1. Load the cart and recompute the quote.
2. For each item: `ExecuteUpdate … SET Stock = Stock − qty WHERE Id = @id AND Stock >= qty AND IsActive`. If 0 rows are affected → rollback and return 409 naming the item.
3. If a coupon is used: `UPDATE … SET UsedCount = UsedCount + 1 WHERE … AND (UsageLimit IS NULL OR UsedCount < UsageLimit)`. If 0 rows → rollback, 409.
4. Create the Order, VendorOrders, OrderItems, CouponRedemption and initial status history.
5. Mock payment. Card: number passes Luhn check; a card ending in `0002` is declined → rollback, 402. On success, PaymentStatus = Paid and all VendorOrders become Paid. Store only last4 and brand; never the card number or CVV. COD: everything stays Pending.
6. Clear the cart. Commit.

**VendorOrder transitions** (enforced in the domain; any other transition throws):
- Pending → Paid (system, card) | Preparing (vendor, COD only) | Cancelled
- Paid → Preparing | Cancelled (PaymentStatus → Refunded when the whole order is cancelled)
- Preparing → Shipped | Cancelled
- Shipped → Delivered (COD: Order.PaymentStatus → Paid once all non-cancelled sub-orders are delivered)
- Any cancellation before Shipped puts the stock back. Customers can cancel their sub-orders while they are Pending/Paid; vendors and admins can cancel up to Preparing.

**Parent Order status** (recomputed on every sub-order change):
- All Cancelled → Cancelled.
- All terminal with ≥1 Delivered → Completed.
- All Pending → Pending.
- Otherwise → Processing.

**Vendors**: only Approved vendors can manage products. Products of non-approved vendors are hidden from the catalog and can't be bought. Vendors only ever see and modify their own products and VendorOrders: take `VendorId` from claims, never from the request.

**Reviews (Phase 9)**: allowed only if the user has an OrderItem for that product in a Delivered VendorOrder. One review per user per product. Created as Pending, admin approves or rejects. Approved reviews recompute AverageRating/ReviewCount.

## §6 Security (public deployment)
- **Identity**: password ≥10 characters with mixed character classes; lockout after 5 failures for 15 minutes; unique email.
- **JWT**: HS256, key ≥32 bytes from config `Jwt:Key` (user-secrets / env), access token lifetime 15 minutes, validate issuer, audience, lifetime and signing key, ClockSkew 30 s. Claims: `sub`, `email`, `role`, `vendor_id?`, `vendor_status?`.
- **Refresh tokens**: 32 random bytes; store only the SHA-256 hash; lifetime 7 days; rotate on every refresh; reusing a revoked token revokes the whole family. Sent as cookie `ps_rt` (`HttpOnly; Secure; SameSite=Strict; Path=/api/auth`). The refresh endpoint also requires the header `X-Requested-With: PocketStore`. Logout revokes the family and clears the cookie. The SPA and API must be served same-site (reverse proxy `/api`).
- **Frontend tokens**: access token in memory only; nothing sensitive in localStorage (only the guest cart and language/currency preferences).
- **Authorization**: role policies plus ownership checks in application services (customer → own orders, addresses and cart; vendor → own products and VendorOrders). Return 404 for resources the user doesn't own. Extra policy: `ApprovedVendor`.
- **Input**: DTOs only, never bind entities; FluentValidation on every request; `pageSize ≤ 50`; slugs and codes normalized.
- **Rate limiting**: auth endpoints 5 req/min per IP; checkout 10/min per user; global 100/min per IP.
- **Errors**: global middleware → RFC 7807 ProblemDetails with a traceId. No stack traces outside Development. Never log passwords, tokens or full card numbers.
- **Transport and headers**: HTTPS redirection, HSTS (prod), ForwardedHeaders (behind proxy), `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`, `X-Frame-Options: DENY`. CSP on the SPA host: `default-src 'self'; img-src 'self' https://images.unsplash.com https://placehold.co data:; connect-src 'self'; frame-ancestors 'none'`.
- **CORS**: explicit origins from `Cors:AllowedOrigins` (dev `http://localhost:5173`), credentials allowed, never `AllowAnyOrigin`.
- **Config**: OpenAPI/Scalar only in Development. Production DB uses a non-sa user; `TrustServerCertificate` only in dev. Migrations run via `dotnet ef migrations bundle` or the `Database:MigrateOnStartup` flag (false in prod).
- **Seed**: passwords come from config (`Seed:AdminEmail`, `Seed:AdminPassword`, `Seed:DemoPassword`). Demo users and products only when `Seed:DemoData=true` (default true in dev, false in prod). The admin is seeded only if the env vars are present.
- **XSS**: React escaping only; no `dangerouslySetInnerHTML`.
- **Supply chain**: pinned versions; before delivery run `dotnet list package --vulnerable` and `npm audit --omit=dev` and fix high/critical findings.

## §7 Images
- No local file storage. `IImageStorageService` (Application) with `ExternalUrlImageStorageService` (Infrastructure). It validates URLs: absolute `https`, host in the allowlist `Images:AllowedHosts` = [`images.unsplash.com`, `placehold.co`], length ≤ 2048. The backend never fetches user-supplied URLs (prevents SSRF).
- The interface leaves room for Cloudinary or Azure Blob later (`Task<string> UploadAsync(Stream, string fileName, CancellationToken)` throws NotSupported for now; `bool IsAllowed(string url)`).
- Seed URLs: for each candidate Unsplash URL, the agent runs `curl -sI` and keeps it only if it returns 200 with an `image/*` content type. Otherwise it falls back to `https://placehold.co/800x800?text=<Product+Name>`. Never invent unverified URLs.

## §8 API surface (prefix `/api`, plural nouns, paginated lists `{ items, page, pageSize, total }`)
- `auth`: POST register, register-vendor, login, refresh, logout; GET me
- `account`: GET/PUT profile; CRUD addresses; PUT addresses/{id}/default
- `categories`: GET tree
- `products`: GET search (`q, categoryId, minPrice, maxPrice, brands[], vendorIds[], inStock, sort=relevance|price_asc|price_desc|newest[|rating], page, pageSize`) with facets; GET {slug}
- `cart`: GET; POST items; PUT items/{variantId}; DELETE items/{variantId}; POST merge
- `wishlist`: GET; POST {productId}; DELETE {productId}
- `checkout`: POST quote (`addressId, couponCode?, currency`); POST orders
- `orders`: GET mine; GET {id}; POST {id}/vendor-orders/{voId}/cancel
- `vendor`: GET dashboard; CRUD products (+variants, images, specs); PATCH variants/{id}/stock; GET orders; POST orders/{voId}/status
- `admin`: GET/POST vendors/{id}/approve|suspend|reject; CRUD categories; CRUD coupons; GET/PUT settings; GET metrics; (Phase 9) reviews moderation
- `settings/public`: tax rate, USD rate, shipping fee, free-shipping threshold
- `/health`
- Search uses EF `LIKE` on name, brand and description (no full-text, because of the deadline).

## §9 Frontend
- **Branding**: "PocketStore" with its own logo and palette (dark navy header, warm accent). The layout follows Amazon patterns but uses no Amazon names, logos or assets.
- **Header**: logo; "Deliver to" showing the user's default address city (cosmetic); category select + search; ES/EN selector; DOP/USD selector; account menu by role; cart count. Plus a sub-bar of top categories and a footer.
- **State**: TanStack Query for server data; Zustand for auth (in memory), cart (guest cart persisted) and preferences (persisted). Search and filter state lives in the URL query.
- **HTTP client**: axios with `withCredentials`. On 401, a single in-flight refresh with a request queue, then retry once; if refresh fails → logout. Typed DTOs live in `api/types`.
- **Money**: `Intl.NumberFormat` (`es-DO`/`en-US`, DOP shows `RD$`). Conversions use the public settings rate; the checkout amounts from the server are the authoritative ones.
- **Cart merge on login**: POST merge with the guest items (quantities summed and capped at stock), then clear the guest cart.
- **Routes**: guarded by role. `/vendor/*` requires Vendor (pending vendors see a "pending approval" page); `/admin/*` requires Admin.
- **Accessibility**: semantic HTML, labels, focus states, responsive from 360 px.

## §10 Testing
- **Domain tests**: pricing calculator (discount allocation remainder, free-shipping threshold, tax after discount, banker's rounding), coupon validity, every allowed and forbidden VendorOrder transition, parent status derivation.
- **Integration tests** (Testcontainers SQL Server, WebApplicationFactory):
  - checkout happy path, where order totals equal the sum of the VendorOrders
  - two parallel checkouts for the last unit → exactly one succeeds and the other gets 409
  - coupon exhausted mid-checkout → full rollback (stock unchanged)
  - repeated Idempotency-Key → same order
  - vendor A cannot modify vendor B's product → 404
  - refresh token reuse revokes the family

## §11 Phases (each ends with commit + report + STOP)
| # | Phase | Read | Definition of Done |
|---|---|---|---|
| 1 | Solution & Domain: projects, references, Directory props, docker-compose (SQL Server dev), `.gitignore`, `.env.example`, all entities/enums/domain services/exceptions, domain tests | §2–§5 | Build ok; domain tests green; PROGRESS/DECISIONS created |
| 2 | Persistence & Seed: DbContext + Identity, Fluent configs (decimals, indexes, uniques, RowVersion, owned snapshot, Restrict), audit interceptor, initial migration, idempotent seeder (Admin, 2 approved vendors, 1 customer + address, 3 root categories with subcategories, ~12 products with 1–4 variants, verified images, coupon `BIENVENIDO10` 10% valid to 2027-12-31 with limit 100, StoreSettings) | §4, §6 Seed, §7 | `docker compose up -d db` + migration applies; seed runs twice with no duplicates |
| 3 | Application & Security: DTOs, validators, repository interfaces + implementations, UnitOfWork with execution-strategy transactions, JWT/refresh services, all application services, IImageStorageService; integration tests | §5, §6, §7, §10 | All §10 tests green |
| 4 | WebApi: controllers per §8, policies, ProblemDetails middleware, rate limiting, CORS, headers, OpenAPI + Scalar (dev), health, `PocketStore.http` with a full flow (register → login → refresh → cart → quote → order → vendor ships → delivered) | §6, §8 | API runs; every request in the .http flow succeeds |
| 5 | Frontend base: Vite + TS + Tailwind v4 theme, i18n ES/EN, currency, layout (header, sub-bar, footer), API client with refresh, login/register/vendor-application pages, role guards, guest cart + merge | §9 | Lint + build ok; login/refresh/logout and cart merge work against the API |
| 6 | Shopping views: Home (hero + category/deal grids), Results (filters, sort, pagination), PDP (gallery, variants, Buy Box, specs, vendor, "No reviews yet"), Cart, Checkout (address, coupon, mock payment, breakdown), Confirmation, My Orders + detail timeline + cancel, Wishlist | §5, §9 | Full purchase through the UI works in ES/EN and DOP/USD |
| 7 | Vendor & Admin panels per §1/§8 (admin metrics: GMV, orders by status, top products, pending vendors) | §8, §9 | Role-gated; ownership enforced; CRUDs work end to end |
| 8 | Deployment & hardening: multi-stage non-root Dockerfiles, compose `prod` profile (API + SQL Server + nginx serving the SPA and proxying `/api` with the CSP headers), prod config via env, vulnerability scans, README (run + deploy) | §6, §12 | `docker compose --profile prod up` serves the app over the proxy; scans show no high/critical findings |
| 9 | (Optional, if time) Reviews & ratings: verified-buyer endpoint, moderation, rating recompute, PDP reviews, rating filter/sort | §5 Reviews | Tests for verified-buyer and duplicate-review rules green |

## §12 Deployment
The target host is not fixed, so stay container-based and host-agnostic. All config comes from env vars documented in `.env.example`: `ConnectionStrings__Default`, `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`, `Cors__AllowedOrigins`, `Seed__*`, `Database__MigrateOnStartup`. TLS is terminated at the host/proxy, and the API trusts forwarded headers only from the proxy.
