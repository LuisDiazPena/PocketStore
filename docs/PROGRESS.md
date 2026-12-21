# PocketStore — Progress

Deadline: 2026-12-20 17:00 (America/Caracas).

## Phase status
| # | Phase | Status |
|---|---|---|
| 1 | Solution & Domain | Done (2026-12-19) |
| 2 | Persistence & Seed | Done (2026-12-20) |
| 3 | Application & Security | Done (2026-12-20) |
| 4 | WebApi | Done (2026-12-20) |
| 5 | Frontend base | Done (2026-12-20) |
| 6 | Shopping views | Done (2026-12-20) |
| 7 | Vendor & Admin panels | Done (2026-12-20) |
| 8 | Deployment & hardening | Done (2026-12-20) |
| 9 | Reviews & ratings (optional) | Done (2026-12-21) |

## Done
### Phase 1
- `backend/PocketStore.slnx` with Domain, Application, Infrastructure, WebApi, Domain.Tests; references Domain ← Application ← Infrastructure; WebApi → Application + Infrastructure (composition root).
- `Directory.Build.props` (net10.0, nullable, XML docs, warnings as errors), `Directory.Packages.props` (CPM, pinned), `global.json` (MTP test runner).
- `docker-compose.yml` (SQL Server dev on 127.0.0.1:1433, healthcheck), `.gitignore`, `.env.example`.
- Domain: all §4 entities except `ApplicationUser` (D-004), enums, value objects, exceptions.
- Pure domain services: pricing, transitions, status policy, mock card, slugs, order numbers, money rounding.
- 99 domain tests green.

### Phase 2
- EF Core 10.0.16 + Identity; `PocketStoreDbContext`, Fluent configs, `AuditInterceptor`, migration `InitialCreate`, `DatabaseInitializer`, idempotent `DatabaseSeeder` (see D-019…D-030).
- `PocketStore.IntegrationTests` with Testcontainers (6 tests).

### Phase 3
- Packages: FluentValidation 12.2.0 (+DI), JwtBearer 10.0.16 (Infrastructure, token issuing); transitive pin `Microsoft.Bcl.Cryptography` 10.0.16 (D-035).
- Application: app exceptions (404/409/401/403/402/400), `PagedResult`, DTOs per feature, manual mappings, validators for every request, repository/query interfaces, `IUnitOfWork`, `IJwtService`, `IIdentityService`, `IImageStorageService`, `AddApplication()`.
- Services: Auth (register, register-vendor, login with lockout, refresh rotation + reuse → family revoke, logout, me), Account (profile, address book with single default), Category (tree + admin CRUD), Catalog (LIKE search, facets, sort, PDP), Cart (add/update/remove, merge capped at stock), Wishlist, Checkout (quote + §5 transaction), Order (mine, detail, customer cancel + restock), VendorProduct (CRUD, variants, images, specs, stock), VendorOrder (list, status changes, dashboard), Admin (vendor approve/suspend/reject, metrics), Coupon CRUD, StoreSettings.
- Infrastructure: EF repositories/query services, `UnitOfWork` (execution strategy, conflict mapping), `IdentityService`, `JwtService` + `JwtOptions` (validated on start), `ExternalUrlImageStorageService` (https + host allowlist, never fetches).
- Integration tests (service level, D-041): checkout happy path (totals = Σ vendor orders), parallel last unit (one wins, one 409), coupon exhausted mid-checkout (full rollback), repeated idempotency key, declined card rollback, vendor A vs B product → 404, refresh reuse revokes family, lockout after 5 failures, vendor ship/deliver → Completed, customer cancel → restock + refund. Total 115 tests green.

### Phase 4
- Packages: Microsoft.AspNetCore.OpenApi 10.0.16, Scalar.AspNetCore 3.6.0, Microsoft.AspNetCore.Mvc.Testing 10.0.16 (tests). No vulnerable packages.
- JwtBearer (MapInboundClaims=false, `sub`/`role`, HS256 only, ClockSkew 30 s), policies Admin/Customer/Vendor/ApprovedVendor, authenticated fallback (D-044); `ClaimsPrincipalExtensions` for user/vendor ids.
- Controllers for all of §8 (auth, account, categories, products, settings/public, cart, wishlist, checkout, orders, vendor products/orders/dashboard, admin vendors/categories/coupons/settings/metrics).
- `ValidationFilter` (FluentValidation per argument), `ApiExceptionHandler` → ProblemDetails + traceId, status-code pages, rate limiting (D-047), CORS from `Cors:AllowedOrigins`, security headers, HSTS (non-dev), HTTPS redirection, ForwardedHeaders, OpenAPI + Scalar (dev only), `/health` with DB check.
- `ps_rt` cookie (HttpOnly, Secure, SameSite=Strict, Path=/api/auth) + `X-Requested-With` check (D-046).
- `src/PocketStore.WebApi/PocketStore.http` full flow; verified end to end with curl against the running API (throwaway SQL container, generated test credentials): every request 2xx, order ends Completed.
- HTTP integration tests (WebApplicationFactory + Testcontainers): full flow incl. idempotent replay and logout, policies 401/403, vendor A vs B → 404, ProblemDetails shape, CSRF header, 429 on the 6th auth call, security headers. Total 122 tests green.

### Phase 5
- `frontend/`: Vite 8 + React 19 + TS 6 strict + Tailwind v4 (`@tailwindcss/vite`) navy/amber theme, ESLint (strict TS, no `any`, no `dangerouslySetInnerHTML`), vitest; exact pinned versions, `npm audit --omit=dev` clean.
- Vite proxy `/api` → http://localhost:5080 (same-site cookie). i18n ES/EN (key parity checked), DOP/USD with `RD$`/`$` (D-054), preferences persisted.
- axios client: in-memory access token, single-flight refresh with `X-Requested-With: PocketStore` + `withCredentials`, retry once, failed refresh → session cleared; startup restore gated by `ps_session_hint` (D-053).
- Layout: header (logo, deliver-to default city, category select + search → `/search?q=&categoryId=`, ES/EN, DOP/USD, role account menu, cart count), category sub-bar, footer, skip link.
- Login, register, vendor application (react-hook-form + zod mirroring API rules, ProblemDetails field errors mapped, 401/429 messages), `RequireRole` guards, vendor pending-approval page, safe `returnTo`.
- Guest cart (localStorage) + merge on customer login, minimal cart page (server/guest).
- Tests: 31 vitest (money, guest cart, single-flight, axios 401/refresh/retry/logout, schemas, returnTo). Verified live through the Vite proxy against the API (throwaway SQL container, generated credentials): login sets `ps_rt` (Path=/api/auth, Secure), me OK, refresh without header 400, with header 200 + rotated cookie, merge adds the guest units, logout 204 clears the cookie. No browser E2E run.

### Phase 6
- Home (hero + free-shipping banner, category grid with subcategories, "new arrivals" and "lowest prices" grids), Results (`/search`: price/brand/vendor/availability filters, sort, pagination, all in the URL, D-058), PDP (`/p/:slug`: gallery, variant picker, Buy Box with qty/stock/Add to Cart/Buy Now for server or guest cart, specs, vendor card, wishlist toggle, "No reviews yet").
- Cart with server subtotal + Proceed to checkout; Checkout (address pick/create, coupon checked through the quote, mock card with Luhn/expiry validation or COD, per-vendor breakdown, server totals in DOP/USD, Idempotency-Key per attempt D-060); Confirmation; My Orders (paginated) + detail (ship-to, payment, per-vendor progress bar, timeline, customer cancel); Wishlist.
- Lazy routes + `react-vendor` chunk (largest app chunk 145 kB, no size warning, D-063). ES/EN keys at parity. 42 vitest tests (search params, idempotency key, card schema/Luhn).
- Backend fix: brand/vendor filters were never bound (D-059) + regression HTTP test. 123 backend tests green.
- Verified through the Vite proxy against the API (throwaway SQL container, generated credentials) with the exact requests the UI builds: search filters/sort, PDP/404, merge + add to cart (2 vendors), wishlist add/list/remove, create address, quote DOP/USD, bad coupon 400, BIENVENIDO10, declined card 402, card order in USD with coupon, idempotent replay, cart emptied, COD order Pending, my orders, detail timeline, cancel + 409 on repeat. All SPA routes/modules served. No browser E2E run (no browser automation available).

### Phase 7
- Vendor panel (`/vendor`, lazy chunk): dashboard (revenue, products, listed, low stock, orders by status), products list (delete → deactivated when ordered), create product with first variant, editor (details/listing, variants with option/price/active edit and stock PATCH, add variant, images by allowlisted URL with main/remove, specs table replace), orders with status filter, ship-to, items, note and only the allowed next statuses (COD Pending → Preparing; card waits for Paid).
- Admin panel (`/admin`, lazy chunk): metrics as tiles/tables (GMV, order count, orders by status, top products, pending vendors with inline approve/reject; scope cut D-068), vendors with status filter and approve/suspend/reject, category tree CRUD (indented, no moving under own subtree, delete only empty leaves), coupons CRUD (immutable code, inclusive UTC days D-070, redeemed → no delete), store settings (tax %, USD rate, shipping fee, free-shipping threshold; refreshes public settings).
- Shared: `components/panel` (PanelShell tabs, PanelCard, StatTile, StatusCountTable, CategorySelect, MutationError), `lib/formRules`, `lib/categories`, `lib/couponDates`, `lib/vendorOrderActions`, `useDop`. ES/EN keys at parity (all literal keys resolve). 52 vitest tests.
- Backend unchanged except new HTTP tests `PanelCrudTests` (3 tests). 126 backend tests green.
- Not done: no live click-through against a running API in this phase (covered by the HTTP tests with the same payloads); no browser E2E.

### Phase 8
- `backend/Dockerfile` (sdk 10.0.405 → aspnet 10.0.16, non-root `app`): targets `api` and `migrator` (EF migrations bundle, connection passed with `--connection`). `frontend/Dockerfile` (node 24.24.0 build → nginx-unprivileged 1.31.7, uid 101) with `nginx/default.conf.template` (SPA fallback, `/api` proxy overwriting X-Forwarded-For, realip from `TRUSTED_PROXY_CIDR`, immutable assets) and `nginx/security-headers.conf` (§6 CSP, nosniff, DENY, referrer policy, HSTS only behind https).
- Compose: dev `db` moved to profile `dev` (`docker compose up -d db` unchanged); profile `prod` = db-certs → sqlserver (digest-pinned, forced TLS 1.2, internal network) → db-init (non-sa logins, retries) → migrate → api (healthcheck) → web; `no-new-privileges` + `cap_drop: ALL` on our images; `deploy/sqlserver/` (gen-cert.sh, mssql.conf, init-db.sql). `.gitattributes` keeps LF for container scripts.
- `.env.example` reorganized (prod vars, API vars, rate limits; DemoData false), README (run + deploy), CLAUDE.md commands.
- Scans: `dotnet list package --vulnerable --include-transitive` → none; `npm audit --omit=dev` → 0.
- Verified with `docker compose -p psverify --profile prod up` (generated throwaway credentials, torn down with `down -v`): SPA + deep links 200 with all headers, assets immutable, full .http flow through nginx (register → login cookie attrs → refresh 400 without header/200 with → address → search → PDP → cart → quote → card order → idempotent replay → vendor Preparing/Shipped/Delivered → Completed), customer → admin 403, auth 429 on the 6th call even with spoofed X-Forwarded-For, app login denied CREATE TABLE, api/web run as 1654/101; two `--force-recreate` restarts: certs kept, no migrations, 13 products (no seed duplicates). No browser E2E.

### Phase 9
- Implemented after the deadline at the user's request (D-079); the empty untracked `InitialMigration` was deleted. No schema change (the `Reviews` table existed since Phase 2; `has-pending-model-changes` → none).
- Domain: `Review.MinRating/MaxRating`, `Product.ApplyApprovedRatings` (banker's rounding); `ReviewTests` (pending on create, rating range, only Pending → Approved/Rejected, summary incl. x.xx5 ties). 111 domain tests.
- Application/Infrastructure: `ReviewService` (approved list, eligibility, create with verified-buyer + duplicate rules, D-080), `ReviewModerationService` (list, approve + recompute in one transaction, reject; D-082), `ReviewRepository`, validators; search `minRating` + `sort=rating` (D-084).
- API: `ReviewsController` (`/api/products/{id}/reviews`, `/eligibility`) and `AdminReviewsController` (`/api/admin/reviews`, approve/reject) (D-081). `.http` flow extended with review + moderation steps (D-085).
- Integration tests: service level (not delivered → 403, stranger → 403, duplicate → 409, parallel duplicates → exactly one stored, pending not public, approve/reject recompute 5 → 4.5, re-moderation 409, rating filter/sort) and HTTP (`ReviewApiTests`: 401/403/404/400/201/409, admin queue/approve, PDP + search show the rating). 142 backend tests green.
- Frontend: `StarRating` (half stars, accessible label) on cards and PDP; PDP reviews section (summary, paginated approved list, verified-buyer form with zod schema, messages for not verified/pending/approved/rejected, sign-in link); search sidebar "N stars & up" + "Best rated" sort in the URL; admin "Reviews" tab (status filter, approve/reject, refreshes catalog caches). ES/EN keys at parity. 56 vitest tests; lint/build clean.
- Not done: no live run against a running API/browser in this phase (covered by the HTTP tests with the SPA's payloads).

## Next
- All phases done. Recommended before delivery: a manual browser click-through on the prod stack (ES/EN, DOP/USD), including writing a review after a delivered order and approving it in the admin panel.

## Known issues / risks
- Schedule: the 17:00 (Caracas) deadline passed during Phase 4 (finished ~18:00 Caracas). The user must decide whether to keep going; SCOPE CONTROL cuts apply.
- `.env.example` was edited locally with real-looking credentials during Phase 5 and later restored to placeholders (matches HEAD; never committed). If any of those values were real, rotate them and keep them only in `.env`/user-secrets.
- The auth rate limit (5/min per IP) also counts refresh: a signed-in user reloading more than ~5 times a minute gets 429 on the startup refresh and appears signed out.
- Running the API needs `Jwt:Key` in user-secrets (see CLAUDE.md Commands).
- Local `dotnet run` against the compose DB failed with a SQL connection timeout (port 127.0.0.1:1433 reachable, DB healthy): the `ConnectionStrings:Default` user-secret probably does not match `.env` (host/port/password), or `localhost` resolves to IPv6 while compose binds 127.0.0.1 only. The agent cannot read secrets; re-run the user-secrets command from CLAUDE.md (now uses `127.0.0.1`).
- No browser-level E2E test of the UI exists; a manual click-through in ES/EN and DOP/USD is recommended before delivery.
- OpenAPI document has no Bearer security scheme yet (Scalar needs the token pasted manually); optional polish.
- No .NET 10 SDK installed locally; .NET 11 SDK builds `net10.0` (D-001). The Docker build uses SDK 10.0.405 and compiles cleanly.
- SQL Server is pinned by digest (16.0.4335.5); refresh the digest deliberately for security updates. Base images (sdk/aspnet/node/nginx) are pinned by patch tag.
- The empty migration `20261220125353_InitialMigration` was deleted (Phase 9). A local database where it was applied keeps an orphan row in `__EFMigrationsHistory`; it is harmless (EF only warns), or reset the local dev DB.
- Admins cannot unpublish an approved review (domain allows moderation only from Pending); add a "hide" transition if moderation after publication is needed.
- Next `docker compose up -d db` recreates the dev container once (image is now referenced by digest); data stays in the `mssql-data` volume.
- The compose prod profile uses the SQL Server Developer edition by default (`MSSQL_PID`); a real production deployment needs a licensed/Express edition or managed SQL.
