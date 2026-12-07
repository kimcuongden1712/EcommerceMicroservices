# Microfrontend architecture plan

**Updated:** 2026-11-29. This overview follows the [baseline index](README.md); detailed decisions and phase gates remain authoritative there.

## Architecture
Use React + TypeScript, Nx and Webpack 5 Module Federation. Shop and Admin have separate shells. Begin with build-time composition; independently deploy stable runtime remotes in Phase 07.
Static assets are served separately by the static host/CDN. Application APIs follow:

~~~mermaid
flowchart LR
    Shop["Shop Shell: Catalog, Account, Basket, Checkout, Orders"] --> GW["Ocelot API Gateway"]
    Admin["Admin Shell: Catalog Admin, Inventory Admin, Order Operations"] --> GW
    GW --> Product["Product.API"]
    GW --> Others["Verified public/Admin service APIs in later phases"]
~~~

BFF is Deferred under ADR-MFE-009. Reconsider only with demonstrated need, cost/benefit review and separate approval. The former experience-route proposal is Rejected (ADR-MFE-015); ADR-MFE-016 approves existing Product public paths through Ocelot.

## Responsibilities
Shells own routes, layouts, platform state, loading/error boundaries, feature flags and telemetry. MFEs own local feature state and API adapters. Shared packages provide presentation, design tokens, authentication interfaces, API conventions, contract types and observability; no shared domain business rules.
Ocelot routes and limits requests without becoming a screen-composition or checkout orchestrator. Domain APIs own persistence, resource authorization, authoritative prices and stock/order decisions. No browser access to internal endpoints, databases or RabbitMQ.

## Product first
Phase 01 delivers workspace/shells, Ocelot and a real public Product catalog slice. Preserve GET /api/v1/categories, /api/v1/products, /api/v1/products/{slug} and /api/v1/media/{assetKey}. Preserve service DTOs, queries, errors and headers. Do not expose Admin routes or a wildcard downstream proxy.
Inventory is pending: display availability unknown; do not add Basket/Checkout behavior. Verify real media objects, not just seed metadata.

## Security and later integrations
Phase 01 is anonymous. Before Phase 02 verify and approve client OIDC Authorization Code + PKCE, Identity support, issuer/audience, redirect/logout and token lifecycle under ADR-MFE-010. No BFF cookie-session assumption or client secret in React.
Admin permissions remain enforced by Product.API; MFA is a production requirement. Same-origin API traffic uses Ocelot. Configure exact origins only when necessary; Garage browser PUT CORS is separate. Later authorized image upload uses Product upload sessions, presigned raw PUT, Ready status and If-Match gallery attachment.

## Roadmap and verification
1. Product platform/catalog: runnable Shop/Admin shell foundations, gateway, public Product journey.
2. Account/Product Admin: verified Identity/Customer and protected catalog/media operations.
3. Basket: verified Basket/Inventory contracts and Buyer ownership.
4. Checkout: server quote, stock hold, idempotent Ordering flow and hosted payment.
5. Orders: Buyer history, snapshots and tracking.
6. Admin operations: approved inventory, fulfillment, cancellation/refund and audit workflows.
7. Runtime independence: versioned remotes, compatibility/integrity, fallback and rollback.

Read the [roadmap](implementation-roadmap/01-phases.md) and independent prompts. Each phase requires acceptance and an explicit human gate. Missing source/contracts remain blockers.
Verify component behavior, module boundaries, contract preservation, browser journeys, authorization, media eligibility, timeout recovery, correlation and remote rollback. No invented performance target or unrun test counted as PASS.
