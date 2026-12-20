# PocketStore — Progress

Deadline: 2026-12-20 17:00 (America/Caracas).

## Phase status
| # | Phase | Status |
|---|---|---|
| 1 | Solution & Domain | Done (2026-12-19) |
| 2 | Persistence & Seed | Done (2026-12-20) |
| 3 | Application & Security | Next |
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
- Domain: all §4 entities except `ApplicationUser` (D-004), enums, value objects, exceptions.
- Pure domain services: pricing, transitions, status policy, mock card, slugs, order numbers, money rounding.
- 99 domain tests green.

### Phase 2
- Packages pinned: EF Core SqlServer/Design 10.0.16, Identity.EntityFrameworkCore 10.0.16, Testcontainers.MsSql 4.17.0; `dotnet-ef` 10.0.16 local tool.
- `ApplicationUser` (Guid v7 ids) + `PocketStoreDbContext : IdentityDbContext`; conventions: decimal(18,2), enums as strings, UTC DateTimes, domain-generated ids (`ValueGeneratedNever`).
- Fluent configs per entity: lengths, unique indexes (slugs, SKU, coupon code, order number, customer+idempotency key, cart+variant, wishlist pair, review user+product), filtered unique default address, RowVersion (variant, settings), owned `ShippingAddress` (`Ship*` columns), Restrict/Cascade per D-020, check constraints per D-021.
- `AuditInterceptor` (CreatedAt/UpdatedAt via change tracker) with `IClock`.
- Migration `InitialCreate`; `DatabaseInitializer` (migrate if `Database:MigrateOnStartup`, then seed) wired in `Program.cs`.
- Idempotent `DatabaseSeeder`: roles, StoreSettings, 3 roots + 9 subcategories, `BIENVENIDO10`, admin (if configured), 2 approved vendors, customer + default address, 13 products / 31 variants with HEAD-verified Unsplash images.
- `PocketStore.IntegrationTests` (6 tests): no pending model changes, init twice = same counts, expected seed content, reference-only seed without config, filtered unique default address, audit timestamps + RowVersion. Total 105 tests green.

## Next (Phase 3)
- DTOs, FluentValidation validators, repository interfaces/implementations, UnitOfWork wrapping transactions in the execution strategy (D-028).
- JWT + refresh token services (§6), all application services, `IImageStorageService` + `ExternalUrlImageStorageService` (§7).
- Integration tests for every §10 case (reuse `SqlServerFixture`; add Mvc.Testing when the API exists).

## Known issues / risks
- Schedule: deadline today 17:00; apply SCOPE CONTROL cuts early if Phase 3 slips.
- Compose DB not exercised locally: no `.env` exists. To run the API: create `.env` from `.env.example`, `docker compose up -d db`, set user-secrets (see CLAUDE.md Commands), `dotnet run --project src/PocketStore.WebApi`.
- No .NET 10 SDK installed; .NET 11 SDK builds `net10.0` (D-001). Runtime 10.0.15 present; packages 10.0.16.
- SQL Server image uses the floating `2022-latest` tag (compose and Testcontainers); pin a CU tag in Phase 8 (D-014).
