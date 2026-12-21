# PocketStore

Multi-vendor marketplace (academic project): customers buy from several vendors in one checkout, vendors manage their own catalog and orders, admins moderate vendors and run the store.

- Backend: .NET 10 Web API, EF Core 10 + SQL Server, ASP.NET Core Identity, JWT + rotating refresh cookie.
- Frontend: React 19 + Vite + TypeScript + Tailwind CSS v4, ES/EN, DOP/USD.
- Spec: [`docs/SPEC.md`](docs/SPEC.md). Status: [`docs/PROGRESS.md`](docs/PROGRESS.md). Decisions: [`docs/DECISIONS.md`](docs/DECISIONS.md).

## Run locally (development)

Requirements: .NET SDK 10 or later, Node.js 24, Docker.

```bash
# 1. Database (SQL Server on 127.0.0.1:1433)
cp .env.example .env            # set MSSQL_SA_PASSWORD
docker compose up -d db

# 2. API secrets (once) — never put them in appsettings
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Server=127.0.0.1,1433;Database=PocketStore;User Id=sa;Password=<MSSQL_SA_PASSWORD>;Encrypt=True;TrustServerCertificate=True" --project src/PocketStore.WebApi
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project src/PocketStore.WebApi
dotnet user-secrets set "Seed:AdminEmail" "<admin-email>" --project src/PocketStore.WebApi
dotnet user-secrets set "Seed:AdminPassword" "<Admin-password-10+>" --project src/PocketStore.WebApi
dotnet user-secrets set "Seed:DemoPassword" "<Demo-password-10+>" --project src/PocketStore.WebApi

# 3. API (migrates and seeds demo data in Development) → http://localhost:5080, Scalar at /scalar
dotnet run --project src/PocketStore.WebApi --launch-profile http

# 4. Web → http://localhost:5173 (proxies /api to the API)
cd ../frontend && npm ci && npm run dev
```

Demo accounts (password = `Seed:DemoPassword`): `customer@example.com`, `vendor.tecnomundo@example.com`, `vendor.casaestilo@example.com`. Mock card `4242 4242 4242 4242` is approved; numbers ending in `0002` are declined.

### Tests

```bash
cd backend && dotnet test                               # domain + integration (needs Docker: Testcontainers)
cd frontend && npm run lint && npm run build && npm test
```

## Deploy (containers)

The `prod` compose profile runs the whole stack on any Docker host:

| Service | Image | Role |
|---|---|---|
| `db-certs` | SQL Server | one-shot: creates the SQL Server TLS certificate in a volume (first run only) |
| `sqlserver` | SQL Server 2022 (pinned digest) | database, forced TLS, private network only |
| `db-init` | SQL Server | one-shot: creates the database and the non-sa logins `pocketstore_migrator` (db_owner) and `pocketstore_app` (read/write only) |
| `migrate` | `backend/Dockerfile` target `migrator` | one-shot: EF Core migrations bundle |
| `api` | `backend/Dockerfile` target `api` | ASP.NET Core, non-root, `Production` |
| `web` | `frontend/Dockerfile` | nginx (non-root) serving the SPA, proxying `/api`, CSP and security headers |

```bash
cp .env.example .env    # fill every placeholder (see comments in the file)
docker compose --profile prod up -d --build
# → http://localhost:8080 (WEB_BIND:WEB_PORT)
```

Notes:
- **TLS** is terminated in front of `web` (host reverse proxy such as Caddy/Traefik/nginx, or a cloud load balancer) and that proxy should redirect HTTP → HTTPS. Set `PUBLIC_ORIGIN` to the public `https://` URL and `TRUSTED_PROXY_CIDR` to the proxy's address so the real client IP reaches rate limiting. HSTS is sent when the proxy forwards `X-Forwarded-Proto: https`.
- The refresh cookie is `Secure`: browsers accept it on `http://localhost` for local checks, but any other host must be served over HTTPS.
- The API trusts forwarded headers only from the `web` container (fixed address on the internal network); the database network has no outside access.
- The API connects with `Encrypt=True` and pins the generated server certificate (`ServerCertificate=`), so `TrustServerCertificate` is never used outside development.
- **Data**: demo users/products are seeded only with `Seed__DemoData=true`; the admin only when `Seed__AdminEmail` and `Seed__AdminPassword` are set.
- **Updates**: `docker compose --profile prod up -d --build` re-runs `db-init` and `migrate` (both idempotent) before restarting the API.
- **Other hosts** (managed SQL, container apps): build the `api`/`migrator`/`web` images, run the migrator with a schema-owner connection string, and set the API variables listed at the end of `.env.example`. Point `web` at the API with `API_UPSTREAM` (host:port).

### Security checks before delivery

```bash
cd backend && dotnet list PocketStore.slnx package --vulnerable --include-transitive
cd frontend && npm audit --omit=dev
```
