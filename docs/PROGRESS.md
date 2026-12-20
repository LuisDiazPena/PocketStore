# PocketStore — Progress

Deadline: 2026-12-20 17:00 (America/Caracas).

## Phase status
| # | Phase | Status |
|---|---|---|
| 1 | Solution & Domain | Done (2026-12-19) |
| 2 | Persistence & Seed | Done (2026-12-20) |
| 3 | Application & Security | Done (2026-12-20) |
| 4 | WebApi | Next |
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
- EF Core 10.0.16 + Identity; `PocketStoreDbContext`, Fluent configs, `AuditInterceptor`, migration `InitialCreate`, `DatabaseInitializer`, idempotent `DatabaseSeeder` (see D-019…D-030).
- `PocketStore.IntegrationTests` with Testcontainers (6 tests).

### Phase 3
- Packages: FluentValidation 12.2.0 (+DI), JwtBearer 10.0.16 (Infrastructure, token issuing); transitive pin `Microsoft.Bcl.Cryptography` 10.0.16 (D-035).
- Application: app exceptions (404/409/401/403/402/400), `PagedResult`, DTOs per feature, manual mappings, validators for every request, repository/query interfaces, `IUnitOfWork`, `IJwtService`, `IIdentityService`, `IImageStorageService`, `AddApplication()`.
- Services: Auth (register, register-vendor, login with lockout, refresh rotation + reuse → family revoke, logout, me), Account (profile, address book with single default), Category (tree + admin CRUD), Catalog (LIKE search, facets, sort, PDP), Cart (add/update/remove, merge capped at stock), Wishlist, Checkout (quote + §5 transaction), Order (mine, detail, customer cancel + restock), VendorProduct (CRUD, variants, images, specs, stock), VendorOrder (list, status changes, dashboard), Admin (vendor approve/suspend/reject, metrics), Coupon CRUD, StoreSettings.
- Infrastructure: EF repositories/query services, `UnitOfWork` (execution strategy, conflict mapping), `IdentityService`, `JwtService` + `JwtOptions` (validated on start), `ExternalUrlImageStorageService` (https + host allowlist, never fetches).
- Integration tests (service level, D-041): checkout happy path (totals = Σ vendor orders), parallel last unit (one wins, one 409), coupon exhausted mid-checkout (full rollback), repeated idempotency key, declined card rollback, vendor A vs B product → 404, refresh reuse revokes family, lockout after 5 failures, vendor ship/deliver → Completed, customer cancel → restock + refund. Total 115 tests green.

## Next (Phase 4)
- Controllers per §8 using the Phase 3 services; JwtBearer validation (`MapInboundClaims=false`, role claim `role`, ClockSkew 30 s), policies incl. `ApprovedVendor`, current-user claims helper.
- Validation filter running FluentValidation; ProblemDetails middleware mapping app/domain exceptions (NotFound 404, Conflict/InvalidStatusTransition 409, PaymentDeclined 402, Unauthorized 401, Forbidden 403, validation/DomainValidation/CouponNotApplicable 400).
- Refresh cookie `ps_rt` + `X-Requested-With` check, rate limiting, CORS, headers, OpenAPI + Scalar (dev), `/health`, `PocketStore.http` full flow; HTTP-level tests with Mvc.Testing.

## Known issues / risks
- Schedule: deadline today 17:00; apply SCOPE CONTROL cuts early if Phase 4 slips.
- Working tree has user changes not made by the agent and left uncommitted: `.env.example` deleted (a local `.env` exists) and an empty migration `20261220125353_InitialMigration` (no-op, snapshot unchanged). Decide: restore `.env.example` (spec §3/§12 requires it) and delete the empty migration, or keep them.
- Running the API now needs `Jwt:Key` in user-secrets (see CLAUDE.md Commands); `.env.example` must gain `Jwt__*`, `Cors__*` in Phase 8.
- No .NET 10 SDK installed; .NET 11 SDK builds `net10.0` (D-001).
- SQL Server image uses the floating `2022-latest` tag; pin a CU tag in Phase 8 (D-014).
