# PHASE-01 — Implementation evidence

**Date:** 2026-11-29 (Asia/Bangkok). **Phase:** Review; awaiting human acceptance. Baseline 0.1 Approved. Phase 02 has not started.

| Task | Status | Acceptance evidence |
|---|---|---|
| TASK-P01-01 | Done | AC-P01-T01: Nx, separate Shop/Admin, seven shared packages, pinned lockfile and boundaries. |
| TASK-P01-02 | Done | AC-P01-T02: actual Product categories/list/detail/media through Ocelot; query/status/ProblemDetails/headers preserved; internal/Admin denied. |
| TASK-P01-03 | Done | AC-P01-T03: Catalog category/search/color/size/price/sort/pagination, detail, variants, real media, loading/empty/error/retry and mobile/keyboard. |

AC-P01-01 locally verified; human phase acceptance pending. Inventory remains Deferred: UI shows Availability unknown. Admin has no protected operations. No BFF, runtime remote deployment or production deployment.

## Delivered files

- frontend/apps/: independently runnable Shop/Admin shells. Shop composes Catalog at build time through its public entry point; Product behavior belongs to the feature.
- frontend/remotes/catalog/src/: routes, pages, components, api, model, state, hooks, tests and index.ts. API adapters map local service DTOs/prices to view models; media URLs must match same-origin GUID paths. Cancellation, correlation and sanitized performance adapters are used.
- frontend/packages/: ui, design-tokens, auth, api-client, contracts, observability, feature-flags. Auth is anonymous; flags and telemetry are foundations only.
- src/ApiGateways/OcelotApiGw/: .NET 10/Ocelot 25.0.3, locked dependencies, four GET mappings, correlation, liveness/readiness, Dockerfile and solution entry. No wildcard/internal/Admin forwarding.
- src/docker-compose.frontend.yml: local gateway only, port 6020. src/docker-compose.sample-media.yml: explicit Development fixture provisioning. Existing full Compose dependencies and Garage CORS unchanged.
- CI checks foundations and synthetic gateway contracts; full Catalog tests require the provisioned Product/MySQL/Garage environment. Remote CI not executed.

[English setup](../../../../frontend/README.md), [Vietnamese setup](../../../../frontend/README-vn.md). Node 22.22.0/npm 10.9.4; Nx 24.1.0, React 19.3.1, TypeScript 5.9.3, Webpack 5.113.0. Module Federation singleton React is configured; remotes/exposes stay empty until Phase 07.

## CR-MFE-P01-001 — Approved and implemented

User issued the exact historical command `APPROVE CR-MFE-P01-001` on 2026-11-29 before the CR command syntax was standardized. The complete record, impact assessment and retained command are in [Change Request Control](../product-architecture/03-change-control.md). Scoped Product dependency repairs and local fixtures are complete; this does not accept the phase or change API contracts.

### DISC-MFE-P01-001 — Resolved

Before repair Product list returned 500: MySQL EF could not translate ordering after record-constructor projection. ProductRepository.GetProductsAsync now uses an anonymous SQL projection, counts filtered products, sorts/pages server-side and then materializes records. Public paths, DTOs, filters and paging semantics are unchanged. Actual MySQL regression covers all three sorts, deterministic pages, category/search/SKU/color/size/price and empty results.

### DISC-MFE-P01-002 — Resolved

Legacy slash-based sample keys violated the one-segment route and GUID-N delivery validation (404). Development seed now uses deterministic 32-hex keys and matching PNG metadata, repairs only known sample references and preserves unrelated primary images. No schema, route or validation changes.

ProductSampleMedia:ProvisionOnStartup is explicit Development-only provisioning through IObjectStorage: 30 generated 480px PNG illustrations; matching objects skipped on repeat. Old objects are not deleted. UI labels sample images as illustrative. No credentials enter browser code and no bucket/CORS changes occur.

Garage rejected optional SDK streaming checksums with Invalid payload signature. The local fixture override sets AWS_REQUEST_CHECKSUM_CALCULATION=WHEN_REQUIRED, allowing signed server-side PUT through the existing adapter. Shared storage code and browser upload behavior are unchanged. Rebuild/restart and repeat startup verified; existing volumes retained.

## Verification

| Command/check | Result | Evidence/limits |
|---|---|---|
| npm ci | PASS | Clean lockfile installation. |
| npm run check | PASS | Format, 10-project boundaries, five import rejection cases, TypeScript, five frontend unit tests, 10 builds. |
| npm run test:gateway | PASS | Four synthetic test groups: query/DTO/status/ProblemDetails/media headers, route/method denial, readiness. |
| npm run test:product | PASS | Three actual MySQL/Garage/Ocelot groups; all 30 images have matching PNG bytes/content type/length and cache directives. |
| npm run verify:product | PASS | Categories/list/detail/detail-provided GUID media 200 direct and via edge; internal/Admin/Swagger/Basket 404; correlation preserved. |
| npm run test:browser | PASS | Nine Chromium tests: actual catalog/filter/page/detail/variant/image journey, empty/404/validation, loading/dependency retry, render/image fallback, shell/config retry, mobile/keyboard. Only negative cases inject failures. |
| dotnet test --solution EcommerceMicroservices.slnx --no-restore | PASS; one SKIPPED | 495 total: 494 passed, 1 skipped, 0 failed. Product: 471 passed. New tests cover MySQL provider translation and idempotent legacy media repair/provision. |
| Generic Garage presigned integration test | SKIPPED | Dedicated OBJECT_STORAGE_TEST_* variables and isolated test bucket absent. Product real Garage read/write/delivery checks passed separately; browser upload outside scope. |
| npm run check:baseline | PASS | English/Vietnamese IDs, task status, pairs and links; does not prove translation quality. |
| npm audit | PASS | Zero reported vulnerabilities at verification. |
| Screenshot review | PASS | frontend/test-results/catalog-desktop.png and product-mobile.png generated and visually inspected; ignored test artifacts. |
| Remote CI, production, protected Admin, direct browser Garage upload | NOT RUN | Outside this local delivery; not claimed. |

Media cache directives remain public, max-age=0, must-revalidate (ordering may normalize). Old nested sample media URL still returns 404 by design. Readiness probes categories only; it does not prove every operation.

Docker Product/MySQL/Garage/gateway remain running. Browser-test servers terminate after tests; start Shop/Admin using setup commands. Existing unrelated PRD/user changes preserved. No commit, push or deployment performed.

## Human Approval Gate

TASK-P01-01 through TASK-P01-03 Done; Phase 01 Review. Review the running implementation and issue APPROVE MFE PHASE PHASE-01 to accept it. Prompt section 14 requires this exact gate before Phase 02; CR approval does not satisfy phase acceptance. Deferred Identity/backend contracts require separate approval.
