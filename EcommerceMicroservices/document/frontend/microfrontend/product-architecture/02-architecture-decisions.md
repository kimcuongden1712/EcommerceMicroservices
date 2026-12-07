# Architecture Decision Log

**Document status:** Approved decisions recorded; Proposed and Deferred decisions require separate approval before implementation.

| ID | Decision | Status | Evidence / constraint |
|---|---|---|---|
| ADR-MFE-001 | Use React and TypeScript for Shop and Admin. | Approved | Explicit user agreement to selected architecture. |
| ADR-MFE-002 | Use Nx and Webpack 5 Module Federation; begin with build-time composition and introduce runtime remotes later. | Approved | Explicit agreement to staged independence. |
| ADR-MFE-003 | Maintain separate Shop Shell and Admin Shell applications. | Approved | Explicit user agreement; privileged UI stays out of Shop bundle. |
| ADR-MFE-004 | Shop boundaries: Catalog, Account, Basket, Checkout, Orders. Admin boundaries: Catalog Admin, Inventory Admin, Order Operations. | Approved | Accepted architecture and roadmap. |
| ADR-MFE-005 | Browser calls microservices through Ocelot API Gateway, with no BFF in the current topology. Never expose internal APIs. | Approved | User decision on 2026-11-29 supersedes the earlier Ocelot → BFF path. |
| ADR-MFE-006 | Deliver an integrated platform first; split stable modules into independently deployed remotes later. | Approved | Explicit selection of staged independence. |
| ADR-MFE-007 | Deliver Product first and include missing Ocelot gateway work in Phase 01. | Approved | User explicitly selected gateway work in the initial phase. |
| ADR-MFE-008 | Domain services remain authoritative for business rules, data ownership and authorization. | Approved | Existing PRD and Product.API contract. |
| ADR-MFE-009 | Defer BFF implementation. Reconsider only with demonstrated need, cost/benefit analysis and separate approval; previous BFF runtime/paths are out of scope. | Deferred | User requested no BFF on 2026-11-29 to reduce complexity. |
| ADR-MFE-010 | Retain the OIDC Authorization Code + PKCE direction; verify and approve client authentication, token lifecycle and logout before Phase 02. Do not assume a BFF session exists. | Deferred | Supersedes the earlier BFF-session design following the no-BFF decision on 2026-11-29. Phase 01 reads anonymous catalog only. |
| ADR-MFE-011 | Deliver the Product vertical slice through Ocelot to Product.API without changing Product API v1. | Approved | User approved the no-BFF path on 2026-11-29. |
| ADR-MFE-012 | Contracts for Customer, Basket, Inventory, Ordering, Payment and Shipping frontend dependencies. | Deferred | Corresponding service source/contracts are unavailable in this checkout. |
| ADR-MFE-013 | Exact production origins and direct Garage upload CORS. | Deferred | Origins are not established; Product CORS defaults empty and Garage CORS is separate. |
| ADR-MFE-014 | Remote manifest, artifact registry, canary policy and rollback targets. | Proposed | Decide and validate in Phase 07 before runtime independence. |
| ADR-MFE-015 | Do not implement the previous /experience/v1/... experience-route proposal. Use existing service routes through the gateway under ADR-MFE-016. | Rejected | Superseded BFF/experience API proposal following the user decision on 2026-11-29. |
| ADR-MFE-016 | Ocelot exposes an allowlist of GET /api/v1/categories, /api/v1/products, /api/v1/products/{slug}, /api/v1/media/{assetKey} to Product.API with unchanged paths/contracts. Admin routes require a later phase and approved authentication design. | Approved | User decision on 2026-11-29; never expose /internal or a wildcard service proxy. |

## Change control

A Proposed decision cannot be implemented as if Approved. A source discrepancy does not silently alter a decision: capture path, observed behavior and impact, stop affected work, and wait for approval. After baseline approval, changes to business behavior, data meaning, API, security, architecture, performance objectives, phase scope, DoD or acceptance criteria require a Change Request and the exact user command `APPROVE CR <id>` before implementation. Follow [Change Request Control](03-change-control.md). A phase's own acceptance gate remains separate.
