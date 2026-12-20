# PocketStore — Decisions

D-001 | 2026-12-19 | Build `net10.0` with the installed .NET 11 SDK; no SDK pin in global.json | No .NET 10 SDK on the machine; the .NET 10 runtime is installed and the SDK targets older TFMs
D-002 | 2026-12-19 | `backend/global.json` sets `test.runner = Microsoft.Testing.Platform` | xUnit v3 rejects the VSTest target on SDK ≥ 10
D-003 | 2026-12-19 | Use xunit.v3 4.0.4 (+ runner.visualstudio 4.0.2, Test.Sdk 18.13.0 for IDEs) | Latest stable xUnit; v2 is in maintenance
D-004 | 2026-12-19 | `ApplicationUser` lives in Infrastructure/Identity (Phase 2); Domain references users by `Guid UserId` only | Keeps Domain free of Identity/EF dependencies
D-005 | 2026-12-19 | Create `PocketStore.IntegrationTests` in Phase 3 together with Mvc.Testing/Testcontainers | A test project with zero tests fails `dotnet test` under MTP
D-006 | 2026-12-19 | Cart line quantity 1–99; guest merge sums quantities and caps at 99 | Spec does not set a limit; prevents abuse and keeps merge deterministic
D-007 | 2026-12-19 | Actors: System → Paid; Vendor → Preparing/Shipped/Delivered and cancel ≤ Preparing; Admin → cancel ≤ Preparing only; Customer → cancel Pending/Paid | Simplest reading of §5; no courier role exists, so the vendor marks delivery
D-008 | 2026-12-19 | Order number date segment in UTC; random part from `RandomNumberGenerator` over an alphabet without 0/O/1/I | Server-independent and unambiguous; uniqueness by DB index
D-009 | 2026-12-19 | `Order` is the aggregate root for sub-order status changes and returns `StockRelease` items; the application service persists the restock | Keeps derived status/payment status consistent; stock updates stay atomic SQL in the service
D-010 | 2026-12-19 | `VendorOrderStatusChange.From` is nullable (creation entry); the system Paid transition is attributed to the customer | Complete timeline without a fake system user
D-011 | 2026-12-19 | Mock card: 12–19 digits, Luhn, brand Visa/Mastercard/Amex else "Card", ends in 0002 → declined | §5 rules plus minimal brand detection for `CardBrand`
D-012 | 2026-12-19 | Vendor and product slugs do not change on rename; category slugs are regenerated on rename | Stable public links for products/stores; categories are admin-managed
D-013 | 2026-12-19 | `TreatWarningsAsErrors=true`; CS1591 suppressed only in test projects | Enforces XML docs on production code; xUnit needs public test classes
D-014 | 2026-12-19 | Dev SQL Server image `mssql/server:2022-latest`, port bound to 127.0.0.1 | Dev only; exact CU tag pinned in Phase 8
D-015 | 2026-12-19 | `InvariantGlobalization` disabled | Needed for diacritic stripping in slugs; SqlClient also requires globalization
D-016 | 2026-12-19 | Vendor status: Pending → Approved/Rejected, Approved → Suspended, Suspended → Approved | Minimal lifecycle for admin approve/suspend in §1
D-017 | 2026-12-19 | Coupon codes: 3–32 chars of A–Z, 0–9, '-', '_' after upper-casing | "Codes normalized" (§6) with a safe charset
D-018 | 2026-12-20 | Create `PocketStore.IntegrationTests` in Phase 2 (supersedes D-005 timing); Phase 2 DoD verified with Testcontainers on the compose image | No local `.env`, and secrets must not be read; tests prove migration + idempotent seed on the same engine
D-019 | 2026-12-20 | Enums stored as `nvarchar(20)` strings; DateTime values read back as UTC through a converter | Readable data, safe enum reordering, `Z` suffix in JSON
D-020 | 2026-12-20 | `Restrict` on every FK except aggregate internals (Cart→Items, Product→Images/Specs, Order→VendorOrders→Items/StatusHistory); Product→Variants is `Restrict` | Spec §4 delete rules; ordered variants are never hard-deleted
D-021 | 2026-12-20 | DB check constraints: variant Stock ≥ 0, cart quantity 1–99, coupon UsedCount ≤ UsageLimit, review rating 1–5 | Last line of defense for the atomic SQL updates at checkout
D-022 | 2026-12-20 | Roles, StoreSettings, category tree and `BIENVENIDO10` seed in every environment; demo users/products need `Seed:DemoData=true` and `Seed:DemoPassword`; admin needs both admin values | §6 Seed gates only demo users/products; the app needs reference data in prod
D-023 | 2026-12-20 | Initial `UsdToDopRate` = 63.00 (admin-editable); rates `decimal(18,4)`, tax rates `decimal(5,4)` | Spec says "seeded" without a value; rates are not money amounts
D-024 | 2026-12-20 | `BIENVENIDO10` window 2026-01-01Z → 2028-01-01Z (exclusive) | "Valid to 2027-12-31" inclusive with the domain's exclusive expiry
D-025 | 2026-12-20 | Password policy: ≥10 chars with upper, lower and digit; symbol optional | Simplest reading of "mixed character classes" without hurting UX
D-026 | 2026-12-20 | `dotnet-ef` 10.0.16 as a local tool (`backend/dotnet-tools.json`); design-time factory with a placeholder connection string; migrations in `Infrastructure/Persistence/Migrations` | No global installs; generating migrations never needs secrets
D-027 | 2026-12-20 | Seeder runs on every startup (idempotent); migrations only when `Database:MigrateOnStartup` (true in Development appsettings, false by default) | §6 Config: prod uses a bundle
D-028 | 2026-12-20 | SQL Server provider uses `EnableRetryOnFailure` | Phase 3 UnitOfWork must wrap explicit transactions in the execution strategy (§11)
D-029 | 2026-12-20 | `IClock` in Application/Interfaces; `RoleNames` in Application/Security | Shared by seed, token issuing and policies without referencing Infrastructure
D-030 | 2026-12-20 | 13 demo products (31 variants, some with zero stock); demo accounts on `example.com` | "~12" with coverage for availability filters and free shipping thresholds
D-031 | 2026-12-20 | FluentValidation validators live in Application and are registered by `AddApplication`; Phase 4 runs them in a WebApi filter; services still clamp paging and the domain still guards | One validation point per request without injecting validators into every service
D-032 | 2026-12-20 | Application services are concrete classes (no interfaces); read models (search/facets, cart snapshots, panel lists, metrics) are Infrastructure query services returning Application DTOs | Less ceremony; projections need EF but DTO shapes stay in Application
D-033 | 2026-12-20 | `IUnitOfWork.ExecuteInTransactionAsync` runs the whole unit inside the execution strategy, clears the change tracker per attempt and joins an existing transaction when nested | Required by retry-on-failure (D-028); retries must not reuse stale tracked state
D-034 | 2026-12-20 | Concurrency: sub-order status changes lock the order row (no-op UPDATE) before loading; refresh rotation is a conditional UPDATE (`RevokedAt IS NULL`); unique violations → `DuplicateKeyException` (409); an idempotency-key race reloads the winning order | Parent status derives from fresh data; two parallel refreshes cannot both win
D-035 | 2026-12-20 | Pin transitive `Microsoft.Bcl.Cryptography` 10.0.16 via `CentralPackageTransitivePinningEnabled` | 10.0.2 (from IdentityModel via JwtBearer/SqlClient) has high-severity GHSA-jhxf-6qff-p2jg; same package, patched version
D-036 | 2026-12-20 | `Idempotency-Key` = 8–64 chars `[A-Za-z0-9_-]`; card request = number, expiry, CVV, holder (validated, never stored); invalid Luhn → 400; order lines without image use a placehold.co placeholder | Spec leaves formats open; `ImageUrlSnapshot` is required
D-037 | 2026-12-20 | Product/vendor slugs get a 5-char random suffix on collision; category slug collisions return 409 | Two vendors may sell same-named products; categories are admin-curated
D-038 | 2026-12-20 | Product management requires an Approved vendor checked in the DB; vendor orders/dashboard only require an existing vendor | Claims may be 15 min stale; suspended vendors must still fulfil open orders
D-039 | 2026-12-20 | Coupon codes are immutable; redeemed coupons cannot be deleted (409); ordered products are deactivated instead of deleted, unordered deletes also remove cart/wishlist rows | Orders snapshot the code; §4 delete rules
D-040 | 2026-12-20 | Search facets are computed before brand/vendor filters; price range = min/max active variant price; relevance = name match first, then newest | Multi-select facets keep their options; SQL Server cannot aggregate a nested MIN
D-041 | 2026-12-20 | Phase 3 integration tests run at service level (real DI + Testcontainers); HTTP tests with WebApplicationFactory arrive with the Phase 4 controllers; the coupon mid-checkout race is simulated with a `DbCommandInterceptor` | No controllers exist yet; the interceptor makes the race deterministic
D-042 | 2026-12-20 | `Jwt:Key` validated at startup (≥32 bytes); Issuer/Audience/lifetimes in appsettings.json; lockout implemented with `UserManager` and one message for unknown email/wrong password | §6; no cookie sign-in in an API
D-043 | 2026-12-20 | Timeline entries with the same timestamp are ordered by target status | Creation and card payment share a timestamp; Guid v7 is not monotonic within a millisecond
