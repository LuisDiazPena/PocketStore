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
