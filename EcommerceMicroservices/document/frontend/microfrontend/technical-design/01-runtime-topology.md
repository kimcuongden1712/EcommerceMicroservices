# Runtime Topology

## Browser applications
Shop and Admin have separate shells, routes, layouts and deployment boundaries. Shells own navigation, loading/error boundaries and telemetry; domain APIs own data and business rules.

## Request path
Static assets: Browser → static host/CDN → Shop or Admin JavaScript.
Application APIs: Browser MFE → Ocelot API Gateway → owning microservice.
Phase 01: Browser → Ocelot → Product.API, using the existing public /api/v1 routes and media route.

Ocelot provides edge routing, route allowlisting, request limits and correlation propagation. It does not compose screen DTOs, host a BFF session, calculate prices or orchestrate checkout. Microservices enforce resource authorization and business validation. Never expose internal APIs, databases, brokers or secrets.
No BFF is implemented under ADR-MFE-009. Reconsider it only with demonstrated need, cost/benefit analysis and separate approval.

Use a same-origin API path through the development/public edge. Cross-origin browser access, if needed, requires exact approved gateway origins. Product.API does not need browser CORS for server-to-server gateway calls. Garage direct-upload CORS remains separate.

## Failure and media behavior
Feature API adapters map service responses into local view models. Future Inventory availability calls use verified gateway routes; do not assume unavailable service contracts. Display unknown availability while Inventory is deferred. Ordering owns checkout orchestration and authoritative totals.
Public media uses the allowlisted gateway path to Product.API. Later authorized upload uses Product's presigned URL for browser → Garage raw PUT; never expose Garage credentials.

## Deployment
Begin with build-time frontend composition and separately runnable Shop/Admin shells. Introduce versioned runtime remotes only after Phase 07 acceptance. A module failure must leave its shell usable with a retry/error state.
