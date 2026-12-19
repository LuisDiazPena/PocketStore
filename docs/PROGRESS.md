# PocketStore — Progress

Deadline: 2026-12-20 17:00 (America/Caracas).

## Phase status
| # | Phase | Status |
|---|---|---|
| 1 | Solution & Domain | Done (2026-12-19) |
| 2 | Persistence & Seed | Next |
| 3 | Application & Security | Pending |
| 4 | WebApi | Pending |
| 5 | Frontend base | Pending |
| 6 | Shopping views | Pending |
| 7 | Vendor & Admin panels | Pending |
| 8 | Deployment & hardening | Pending |
| 9 | Reviews & ratings (optional) | Pending |

## Done
### Phase 1
- `backend/PocketStore.slnx` with Domain, Application, Infrastructure, WebApi, Domain.Tests; references Domain ← Application ← Infrastructure; WebApi → Application + Infrastructure (composition root).
- `Directory.Build.props` (net10.0, nullable, XML docs, warnings as errors), `Directory.Packages.props` (CPM, pinned), `global.json` (MTP test runner).
- `docker-compose.yml` (SQL Server dev on 127.0.0.1:1433, healthcheck), `.gitignore`, `.env.example`.
- Domain: all §4 entities except `ApplicationUser` (D-004), enums, value objects (`ShippingAddress`, `VariantSpec`, `CartLine`, `StockRelease`, `OrderItemSnapshot`, `OrderPlacement`), exceptions.
- Pure domain services: `OrderPricingCalculator`, `VendorOrderTransitions`, `OrderStatusPolicy`, `MockCardAuthorizer`, `SlugNormalizer`, `OrderNumberGenerator`, `Money.Round`.
- 99 domain tests green (pricing, allocation remainder, transitions, parent status, refunds/COD payment, coupons, cart merge, category depth, stock).

## Next (Phase 2)
- `ApplicationUser` (Identity, Guid keys) in Infrastructure; DbContext + Fluent configs (backing fields for the private collections, decimals, indexes, filtered unique default address, RowVersion, owned `ShippingAddress`, Restrict deletes).
- Audit interceptor writes `CreatedAt`/`UpdatedAt` via `entry.Property(...)` (no public setters in Domain).
- Initial migration + idempotent seeder (verify Unsplash URLs with `curl -sI`).
- Requires a local `.env` with `MSSQL_SA_PASSWORD` (user creates it from `.env.example`) before `docker compose up -d db`.

## Known issues / risks
- Schedule: one day to deadline; apply SCOPE CONTROL cuts early if Phase 3 slips.
- No .NET 10 SDK installed; .NET 11 SDK builds `net10.0` (D-001). The runtime 10.0.15 is present.
- SQL Server image uses the floating `2022-latest` tag; pin a CU tag in Phase 8 (D-014).
- `PocketStore.IntegrationTests` project not created yet; created in Phase 3 (D-005).
