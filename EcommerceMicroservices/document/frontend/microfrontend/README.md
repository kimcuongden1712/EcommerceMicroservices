# Microfrontend Baseline

**Version:** 0.1
**Status:** Approved — user issued APPROVE MFE BASELINE on 2026-11-29.
**Plan:** [Plan suggestion](PLAN.md).
**Last verified:** 2026-11-29

This baseline defines the frontend architecture and gated implementation path for EcommerceMicroservices. Read this index and approved baseline documents before planning or changing frontend code.

## Document map

| Group | Documents | Purpose |
|---|---|---|
| Overview | [Architecture plan](PLAN.md) | Browser → Ocelot → microservices diagram; current scope has no BFF. |
| Product & Architecture | [Goals and Scope](product-architecture/01-goals-scope.md), [Architecture Decision Log](product-architecture/02-architecture-decisions.md), [Proposed Change Request Control](product-architecture/03-change-control.md) | Goals, scope, decisions and a draft change assessment/approval workflow. The new workflow awaits CR-MFE-BASE-001 approval. |
| Technical Design | [Runtime Topology](technical-design/01-runtime-topology.md), [Source Code Structure](technical-design/02-source-code-structure.md), [API Contracts and Dependencies](technical-design/03-api-contracts-and-dependencies.md), [Security and Authentication](technical-design/04-security-and-authentication.md), [Delivery and Observability](technical-design/05-delivery-and-observability.md) | Runtime flows, code organization, contracts, security and operations. |
| Implementation Roadmap | [Phases](implementation-roadmap/01-phases.md) | Ordered phases, dependencies, measurable outputs and gates. |
| Implementation evidence | [Phase 01 results and discrepancies](implementation-roadmap/02-phase-01-evidence.md) | Completed task evidence, resolved Product discrepancies and approved CR-MFE-P01-001. |
| Agent Prompts | [Phase 01](agent-prompts/phase-01-product-platform.md), [Phase 02](agent-prompts/phase-02-account.md), [Phase 03](agent-prompts/phase-03-basket.md), [Phase 04](agent-prompts/phase-04-checkout.md), [Phase 05](agent-prompts/phase-05-orders.md), [Phase 06](agent-prompts/phase-06-admin-operations.md), [Phase 07](agent-prompts/phase-07-runtime-independence.md) | Independent prompts with source-of-truth, scope, tests, outputs and approval gate. |

Vietnamese documents use the suffix -vn; for example [README-vn](README-vn.md). Each listed document has a matching Vietnamese file. Stable ADR, PHASE, TASK and AC identifiers must match across each language pair. Update both files in the same change. English is the compact implementation reference; Vietnamese is the equivalent human-readable version.

## Baseline rules

1. Read this baseline before planning, coding, testing or changing architecture.
2. Every architecture decision has exactly one status: Proposed, Approved, Rejected or Deferred.
3. Do not change an Approved architecture decision, API contract or phase scope without an approved change request.
4. If source or runtime evidence conflicts with this baseline, record the evidence and impact, stop affected work, and wait for explicit approval.
5. Every phase has its own prompt, inputs, outputs, Definition of Done, Acceptance Criteria and Human Approval Gate.
6. Start a later phase only after the prior phase is reviewed and explicitly accepted.
7. A file list is not a phase result. Demonstrate a running vertical slice or report a dependency blocker.
8. Use APPROVE MFE BASELINE for baseline acceptance and APPROVE MFE PHASE <id> for phase acceptance. Approval applies only to the reviewed package.
9. Each linked phase prompt is the canonical location for its task definitions and statuses; the roadmap is a summary. Mirror content and status changes across English/Vietnamese files in the same change.

## Proposed baseline amendment

CR-MFE-BASE-001 proposes a formal change-control workflow for all baseline-affecting business, data, API, security, architecture, performance, scope and acceptance changes. The draft is reviewable at [Change Request Control](product-architecture/03-change-control.md); it is not effective until the user issues `APPROVE CR CR-MFE-BASE-001`.

## Assessment recorded before implementation

Product.API source and documented v1 public, admin and media contracts are present. Compose references an Ocelot build context whose source is absent; the user approved adding gateway work to Phase 01. WebHealthStatus is an operations health UI, not a storefront or admin frontend. Identity is referenced as an external container image. Customer, Basket, Inventory, Ordering and Saga source projects are absent in this checkout. Their frontend integrations remain Deferred until source contracts and runtime behavior are verified.

The current environment provides Node v22.22.0 and npm 10.9.4; this checkout has no package.json, lockfile or Node version file. Phase 01 must check compatibility and pin the selected workspace toolchain. Product.API sample seeding creates Published catalog records and image metadata; existence of the corresponding media objects in Garage has not been verified and must be checked before browser image acceptance.

Product.API registers CORS with an empty default origin allowlist. A same-origin gateway deployment does not need browser CORS to Product.API. Direct browser upload to Garage needs a separately approved exact origin and Garage CORS setup; do not enable either with wildcard origins.

## Current implementation status

Phase 01 implementation is complete and in Review. TASK-P01-01, TASK-P01-02 and TASK-P01-03 are Done. User approved CR-MFE-P01-001; Product list/media defects are resolved and the real Catalog journey passes local tests. See the bilingual evidence report. Await APPROVE MFE PHASE PHASE-01; Phase 02 has not started.

## Approval record

The user explicitly accepted React and TypeScript, Nx, Webpack 5 Module Federation, separate Shop and Admin shells, journey-oriented MFE boundaries, Ocelot routing to microservices (BFF deferred by the user on 2026-11-29), staged runtime independence, and Product-first delivery with gateway included in Phase 01. BFF is Deferred, the previous experience routes are Rejected, and unverified backend/auth contracts remain Deferred in the decision log. Baseline v0.1 accepted by the user with APPROVE MFE BASELINE on 2026-11-29. Phase 01 explicitly started by the user on the same date. This does not approve Deferred decisions or accept Phase 01.
