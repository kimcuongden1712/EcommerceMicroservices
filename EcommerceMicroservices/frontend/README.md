# Frontend development

Read the [approved baseline](../document/frontend/microfrontend/README.md) and the current phase prompt before changing code. Phase 01 is in Review: Catalog works through Ocelot after approved CR-MFE-P01-001 repairs; human phase acceptance is pending. No BFF, authentication flow or runtime remote deployment is implemented.

## Toolchain and commands

Node 22.22.0 / npm 10.9.4; exact dependencies are in package.json and package-lock.json. Nx 24 runs native Webpack 5 targets. Module Federation shares singleton React dependencies; the remote/expose maps are intentionally empty until Phase 07. Feature composition will initially use public source entry points at build time.

From frontend/:

```powershell
npm ci
npm run shop       # http://127.0.0.1:4200
npm run admin      # http://127.0.0.1:4201
npx nx build shop-shell
npx nx build admin-shell
npm run check     # formatting, boundaries, TypeScript, tests, ten project builds
npm run check:baseline # bilingual IDs/statuses and local documentation links
npx playwright install chromium
npx playwright test
npm audit
npm run test:gateway # synthetic downstream; build the gateway first
npm run verify:product # actual Product chain
npm run test:product # actual MySQL/Garage/Ocelot regression
```

Each shell loads its own public/runtime-config.json. This contains only application identity and release; never put secrets or service origins in it. The JSON is also emitted into its production artifact. Serve production artifacts with SPA fallback, the documented CSP/security headers and same-origin /api routing to Ocelot. Production deployment is outside this phase.

The development servers proxy /api to localhost:6020 (Ocelot), never to Product.API. Shop composes Catalog through its public interface; feature-owned adapters make Product calls. Shop and Admin have separate entry points, route/layout ownership, loading/configuration failure/retry handling and keyboard skip links. Admin has no operational controls until Identity is approved.

## Projects and boundaries

apps/ contains shells. packages/ contains seven shared libraries. Catalog and future feature modules live under remotes/ with a public src/index.ts interface. The TypeScript AST boundary check covers imports, exports, dynamic imports and require: no relative cross-project paths, internal entry points, shared-to-feature dependencies or cross-feature imports. Shared contracts contain only frontend protocol types; no backend entities or Product DTOs. Nx discovers and builds every project independently. Root NuGet ignore rules are explicitly overridden for frontend source packages.

API client sends anonymous same-origin reads with cancellation and correlation IDs, preserves ProblemDetails and does not retry automatically. Features own retry UX. Observability currently provides a sanitized performance adapter; no external telemetry backend is configured. Auth and flags are anonymous/inactive foundations, not implementations of deferred features.

## Local gateway

With Product.API reachable on localhost:6002, from the repository root:

```powershell
dotnet run --project src/ApiGateways/OcelotApiGw --urls http://127.0.0.1:6020
```

Alternatively, with product.api attached to ecommerce_microservices:

```powershell
docker compose -f src/docker-compose.frontend.yml up -d --build
```

The opt-in Compose file starts only the gateway. It does not start absent microservices or change Garage CORS. Product:Origin is trusted gateway server configuration (environment override Product__Origin), never client configuration. /health/live reports gateway liveness; /health/ready probes categories only and is not proof that every Product route works.

Only GET categories, product list, one-segment product detail and one-segment media are forwarded. Internal, Admin, Swagger, other services and mutation methods return 404 at the edge. Media retains its original single-segment GUID contract.

See the [Phase 01 evidence](../document/frontend/microfrontend/implementation-roadmap/02-phase-01-evidence.md) for verified results, resolved discrepancies and the phase acceptance gate.

## Development sample media

From src/, reuse the provisioned server environment without printing its secrets:

```powershell
docker compose --env-file Infrastructure/Garage/.env.product-api-local -f docker-compose.yml -f docker-compose.override.yml -f docker-compose.sample-media.yml up -d --build --no-deps product.api
```

Start the existing MySQL and Garage dependencies first. This explicit Development override provisions 30 illustrative PNG objects using deterministic GUID-N sample keys and matching metadata; repeats skip matching objects and preserve unrelated primary images. It sets AWS_REQUEST_CHECKSUM_CALCULATION=WHEN_REQUIRED for Garage-compatible signed SDK PUTs, without changing the shared adapter or bucket policy. Do not use it for production data. The UI labels sample artwork. Full Catalog browser tests require this local stack; CI runs shell foundations only until equivalent isolated dependencies are configured. Form filters are URL-based, page size is 12, and sort values match Product v1 (newest/priceAsc/priceDesc). Availability stays unknown; no cart/checkout action is provided.
