# Aptabase — Tester Environment Deploy Notes

## Baseline

- Repository: `Smartesting/aptabase` (fork of `aptabase/aptabase`), branch `tester-env-baseline`.
- Baseline commit: `5a8936852a20c26267ffaefd3544f91e3ca94135`
- Tester-env patch: Program.cs — HTTPS scheme-forcing and HSTS made conditional on `DISABLE_HTTPS_FORCE != "true"` env var. Without this, cookies are marked Secure (via `Request.Scheme = "https"`) and rejected by the browser over plain HTTP.

## Deploy

From the fork checkout root (`apps/aptabase/` when used as a tester-env submodule):

```bash
./tester-env deploy
```

This builds the app from this checkout via Docker Compose (`docker-compose.tester-env.yml`), starts Postgres 15 + ClickHouse 23.8, runs migrations, and creates the admin user via a JWT magic-link token.

**Environment:**

| Variable | Default | Notes |
|---|---|---|
| `APP_PORT` | `8080` | Host port |
| `BASE_URL` | `http://<bridge-gateway>:8080` | Used for redirects; derived live from `docker network inspect bridge` (same origin ts-runner hands browsers), because executor-spawned browser containers cannot resolve `host.docker.internal`. Override with `TESTER_ENV_HOST_GATEWAY`. |
| `DISABLE_HTTPS_FORCE` | `true` | Required for HTTP testing |
| `AUTH_SECRET` | `tester-env-aptabase-secret-key-2026` | Must match token generation |
| `APTABASE_SOURCE_DIR` | submodule path | Source directory for the build context |

## Credentials

- Email: `admin@test.com`
- Auth: Magic-link only (no password). Run `./tester-env login-link` to generate a one-time token URL.
- Token type: `Register` (creates account if missing + logs in) or `SignIn` (login only).
- Token TTL: 86400s (24h) by default. Use `--ttl-seconds` to override.

## Seed

After deploy:
```bash
./tester-env seed
```

Creates two apps with ClickHouse analytics events:

| App | Key | Daily Users | Sessions | Events |
|---|---|---|---|---|
| SwiftCart Mobile | `A-SH-4829130571` | 5 | 5 | 18 (release) + 18 (debug) |
| HarborOps Console | `A-SH-6392748105` | 4 | 4 | 12 (release) + 12 (debug) |

Timestamps are rolling within the last hour so the default Debug / Last 24 hours dashboard populates immediately.

## Reset

```bash
./tester-env reset
```

Removes all containers and volumes (Postgres + ClickHouse data). Re-deploy creates a fresh database.

Full reset + deploy + seed + verify cycle:
```bash
./tester-env reset && ./tester-env deploy && ./tester-env seed && ./tester-env verify
```

## Verify

```bash
./tester-env verify
```

Checks: health endpoint, auth redirect, seeded apps in Postgres, ClickHouse row counts (18+18 for SwiftCart, 12+12 for HarborOps), and dashboard stats API (daily users, sessions, event counts, top events).

## Browser Smoke

1. Open the Browser URL printed by deploy (`http://<bridge-gateway>:<port>`) in a browser.
2. Enter `admin@test.com` on the login page and submit.
3. Generate a magic link: `./tester-env login-link`
4. Navigate to the generated URL. The browser redirects to the home dashboard (absolute redirect stays on the same bridge-gateway origin).
5. Verify: the home page shows "Welcome" header, sidebar with navigation, and a "New App" button.
6. Create a smoke app via the "New App" flow. Confirm it appears in the Home apps list, Settings page, and sidebar.

## Parallel Runs

`--run-id <id>` isolates compose project names and image tags.
Different `--port` values avoid host port conflicts.

```bash
./tester-env deploy --run-id run-001 --port 8081
./tester-env deploy --run-id run-002 --port 8082
```

## Evidence

- **source_build**: PASS. Built from editable source via root Dockerfile (multi-stage: .NET 8 SDK + Node 18 webapp → aspnet:8.0 runtime). Postgres migrations run on startup. App binds 0.0.0.0:8080.
- **browser_smoke**: PASS. Auth magic link works, home dashboard loads, created `Smoke App 20260523` visible in Home/Settings/sidebar.
- **mutation_smoke**: PASS. Temporary LoginPage heading mutation browser-visible. Source restored and app rebuilt clean.
- **data_seed**: PASS. Seed CLI creates SwiftCart Mobile + HarborOps Console with ClickHouse events. Browser verified Home list and dashboards: SwiftCart 5 daily users/5 sessions/18 events, HarborOps 4 daily users/4 sessions/12 events.
- **reset**: PASS. `./tester-env reset` removes containers + volumes. Re-deploy creates fresh state. Supports parallel runs.
