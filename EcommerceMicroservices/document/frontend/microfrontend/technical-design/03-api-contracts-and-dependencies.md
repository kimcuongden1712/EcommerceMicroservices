# API Contracts and Backend Dependencies

## Contract ownership

Browser calls approved public/Admin service contracts through Ocelot. Domain APIs own routes, versions, DTOs and business rules. Frontend API adapters map responses into local view models. There is no BFF or new experience contract; the former ADR-MFE-015 is Rejected and ADR-MFE-016 defines the current gateway allowlist.
## Product v1 available in this checkout

- Public: GET /api/v1/categories, GET /api/v1/products, GET /api/v1/products/{slug}, GET /api/v1/media/{assetKey}.
- Admin: category, product and variant endpoints under /api/v1/admin; mutations use ETag/If-Match and Product permissions.
- Media: upload session, status, gallery attachment and public delivery are documented in the Product API contract. Direct upload uses the returned short-lived URL.
- Errors: application/problem+json with status and code; preserve ETag, Location and correlation behavior.
- Public catalog may use edge caching. Admin and internal data are no-store. Checkout must resolve current Product data on the server.

### Gateway allowlist — ADR-MFE-016 Approved

Source PublicCategoriesController, PublicProductsController and ProductImageDeliveryController confirm Product routes as of 2026-11-29. Ocelot preserves paths/contracts:

| Method | Browser-facing Ocelot route | Downstream Product.API |
|---|---|---|
| GET | /api/v1/categories | /api/v1/categories |
| GET | /api/v1/products | /api/v1/products |
| GET | /api/v1/products/{slug} | /api/v1/products/{slug} |
| GET | /api/v1/media/{assetKey} | /api/v1/media/{assetKey} |

Preserve service queries, success DTOs, ProblemDetails, statuses and headers; do not create screen DTOs in the gateway. Preserve media Content-Type and Product.API Cache-Control; do not default to longer image caching than the service permits. No wildcard or /internal route. Admin routes are not public in Phase 01. Contract/API tests and runtime verification remain required during implementation.
## Deferred dependencies

| Capability | Owning service | Current evidence | Frontend state |
|---|---|---|---|
| Account and address book | Identity, Customer | Identity image only; Customer source absent | Deferred pending source/runtime contract. |
| Basket and availability | Basket, Inventory | Compose entries only | Deferred; do not guess DTOs or routes. |
| Checkout and payment | Ordering/Saga, Inventory, Payment | Source absent; Payment is planned within Ordering | Deferred; browser cannot price, reserve or initiate payment. |
| Order history and shipping | Ordering, Shipping | Source absent; Shipping is planned within Ordering | Deferred pending contract and status model. |
| Inventory administration | Inventory | Source absent | Deferred pending authorization and audit contract. |

When dependency source is added, assess routes, DTOs, auth scopes, error behavior, retry/idempotency and tests. Record discrepancies and wait for approval before editing the Approved baseline.

## Browser behavior

Treat ProblemDetails as the stable failure envelope. Show field errors for validation, a conflict state for 409, refresh-and-retry guidance for 412/428, and trace ID for support. Do not blindly retry writes. Respect pagination, normalized query, product slug and SKU identity. Never treat cached availability as a checkout decision.