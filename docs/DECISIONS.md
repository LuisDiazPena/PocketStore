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
