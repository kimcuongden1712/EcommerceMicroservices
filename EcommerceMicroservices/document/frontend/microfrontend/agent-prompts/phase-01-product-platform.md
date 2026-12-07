# PHASE-01 — Product Platform and Catalog

## 1. Context
Implement this EcommerceMicroservices phase under the accepted staged Microfrontend architecture. This prompt does not itself prove phase approval.

## 2. Source of Truth
Read document/frontend/microfrontend/README.md, the architecture decision log, relevant technical-design docs, the roadmap, this prompt, then the owning service source/contracts. Approved baseline outranks proposals. Source evidence exposes discrepancies but does not silently amend the baseline.

## 3. Objective
Create the minimum Shop/Admin platform and a running public Product catalog through Ocelot to Product.API. Gateway source is absent; the user approved adding gateway work to this phase.

## 4. Preconditions
**Phase inputs:** Baseline, phase-specific source/contracts and environment stated below, plus accepted artifacts/evidence from the previous phase.
Product.API source and v1 contract exist. ADR-MFE-016 approves the existing Product public routes through Ocelot; ADR-MFE-009 is Deferred and ADR-MFE-015 Rejected, neither is an entry gate. Do not assume production Identity is ready.
- APPROVE MFE BASELINE has been recorded.
- The previous phase, if any, was explicitly accepted.
- Required decisions are Approved and required dependencies are Available. Otherwise report evidence and stop dependent work.

## 5. Repository Assessment
Before editing, inspect git status, applicable instructions, exact source/contracts, tests, build/deploy topology and dependency availability. Preserve existing caller changes. Compose entries and image names are not source contracts. Report discrepancies and stop affected work for approval.

## 6. Scope

The task definitions below are the canonical Phase 01 work items. The roadmap links here and keeps a short summary. Status changes must be mirrored in the Vietnamese prompt in the same update.

### TASK-P01-01 — Create frontend workspace and shell foundations

**Goal:** Establish a runnable React/TypeScript Nx workspace with separate Shop and Admin shells and enforceable shared-package boundaries.

**Definition of Ready (DoR):**
- The baseline has been accepted with APPROVE MFE BASELINE, and Phase 01 has been explicitly requested.
- Repository assessment confirms there is no existing frontend workspace or package manifest to merge with; Node/npm compatibility with the selected Nx release has been checked.
- ADR-MFE-001 through ADR-MFE-004 remain Approved.

**Scope:**
- Create the Nx workspace under frontend/, using React, TypeScript and Webpack 5 Module Federation configured for initial build-time composition.
- Create independently runnable shop-shell and admin-shell applications with separate route roots, layouts, runtime configuration and loading/error boundaries.
- Establish shared-package boundaries for ui, design-tokens, auth, api-client, contracts, observability and feature-flags; add dependency rules that prevent cross-feature internal imports.
- Pin compatible tool versions and commit the npm lockfile; document local install, serve, test and build commands.

**Dependencies:** Approved baseline and ADR-MFE-001–004; Node/npm available; repository assessment complete. No predecessor task.

**Acceptance Criteria / Definition of Done — AC-P01-T01:** A clean npm install from the lockfile succeeds; both shells can be served and production-built independently; dependency-boundary checks pass; neither shell contains Product/business API behavior; setup and verification commands are documented.

**Task Status:** Done

**Evidence:** [Phase 01 verification and discrepancies](../implementation-roadmap/02-phase-01-evidence.md); AC-P01-T01 passed on 2026-11-29.

### TASK-P01-02 — Implement Ocelot gateway and Product API routing

**Goal:** Establish the local request chain from each shell through the public gateway to Product.API while exposing only the approved public Product catalog surface.

**Definition of Ready (DoR):**
- TASK-P01-01 is Done and its evidence is recorded.
- ADR-MFE-016 is Approved; the public Product route allowlist in technical design has been read and checked against source.
- Product.API public v1 routes are verified against controller source/OpenAPI; Ocelot source absence at the Compose-referenced path has been reconfirmed.
- Local Product.API and required development dependencies can be started or their blockers are documented.

**Scope:**
- Add Ocelot source at the path already referenced by Compose; preserve the existing deployment path and avoid unrelated Compose changes.
- Implement only the approved public Product GET routes for categories, product listing and product detail; preserve Product v1 query, response and ProblemDetails semantics.
- Route public Product media through an explicit allowlisted Ocelot/edge path to Product.API preserving Product media response headers.
- Do not expose Admin business operations or invent an Identity flow in this task.
- Add local development wiring and health/readiness behavior for the gateway chain.

**Dependencies:** TASK-P01-01 Done; ADR-MFE-016 Approved; Product.API source/contract and runnable local dependency path available.

**Acceptance Criteria / Definition of Done — AC-P01-T02:** Gateway project builds and runs in the development environment; approved category/list/detail routes return expected Product v1 results and errors; public media is reachable only through its allowlisted route; no internal Product API route is browser-accessible; no Admin business route is exposed.

**Task Status:** Done

**Evidence:** CR-MFE-P01-001 Approved and repaired; three real MySQL/Garage/Ocelot regression groups pass. AC-P01-T02 satisfied; TASK-P01-03 DoR met.

### TASK-P01-03 — Deliver the public Product catalog vertical slice

**Goal:** Let a visitor browse the real published Product catalog and open a product detail page through the Shop shell and approved gateway chain.

**Definition of Ready (DoR):**
- TASK-P01-01 and TASK-P01-02 are Done with verification evidence.
- ADR-MFE-016 is Approved and Product API is reachable through the local request chain.
- Published sample catalog data is available. For image acceptance, verify the referenced media object actually exists and is readable in configured storage; database seed metadata alone is insufficient.
- No Inventory integration is assumed; the UI must represent availability as unknown.

**Scope:**
- Build the Catalog module for category navigation, paged/filterable product listing, product detail, variant presentation and Product media.
- Use only the approved Ocelot gateway and public media route; keep service-response/view-model mapping inside the module's API adapter.
- Implement loading, empty, validation/API error and retry states; support responsive layout and keyboard navigation.
- Display availability as unknown because Inventory is deferred; do not add Basket or checkout behavior.

**Dependencies:** TASK-P01-01 and TASK-P01-02 Done; approved Product route mapping; Product.API and valid published sample/media data available.

**Acceptance Criteria / Definition of Done — AC-P01-T03:** In a browser, a visitor can open the Shop shell, browse published categories/products, apply supported catalog filters, open a detail page and load its public image through the approved chain. Empty, not-found and dependency-failure states are understandable; mobile/keyboard checks pass; availability is not misrepresented as confirmed stock.

**Task Status:** Done

### Task status lifecycle

**TASK-P01-03 evidence:** Catalog production build, five frontend unit tests and nine browser checks passed; see the bilingual Phase 01 evidence report. AC-P01-T03 and AC-P01-01 locally verified; phase acceptance pending.

Use only Not Start, In-progress, Review and Done. Move a task to Done only after its task-level acceptance criteria pass and evidence is recorded. Keep English and Vietnamese task statuses synchronized.

## 7. Out of Scope
Do not implement Account, Basket, Checkout or Orders. Do not expose Product internal routes. No Admin production login, direct Garage upload E2E, unapproved CORS or production deployment.
- Later phases or unrelated services, schemas, API/events or PRD features.
- Bypassing gateway, browser access to internal APIs, changing Approved decisions, unapproved origins or production deployment.
- Inventing behavior for unavailable services or claiming unrun checks passed.

## 8. Implementation Instructions
Confirm the Compose-referenced gateway source is absent before adding it. Verify every Product route against controllers/OpenAPI. Preserve same-origin browser calls and avoid fabricated identity integration.
- Deliver one end-to-end vertical slice before broadening coverage.
- Follow Approved decisions and verified service contracts. Domain rules and resource authorization remain in owning APIs.
- Use same-origin service API routes through Ocelot and typed DTO mapping; keep module boundaries explicit.
- Stop and submit a discrepancy/change request if implementation needs a different API, technology or phase boundary.

## 9. Testing Requirements
Test categories/list/detail/media, filtering/pagination, 404 and ProblemDetails, route allowlist, gateway contract preservation, no internal-route exposure, shell fallback and keyboard/mobile.
- Run applicable unit/component, contract, integration, browser and security tests.
- Cover loading, empty, validation, authorization, dependency failure and retry behavior as applicable.
- Mark unavailable checks SKIPPED or BLOCKED with reason, never PASS.

## 10. Documentation Requirements
Update English and matching -vn documents in the same change. Preserve ADR/PHASE/TASK/AC identifiers. Record observed routes, dependencies, config, tests, evidence and unresolved decisions. Do not rewrite baseline decisions without approval.

## 11. Definition of Done
**Phase outputs:** Running vertical slice and verification evidence stated by this phase scope/AC, with synchronized documentation.
- A running vertical slice matches the Approved contract and scope.
- Required tests pass; skipped/blocked tests are explicit.
- No discrepancy is silently accepted; both language versions are synchronized.
- Changes are reviewable and no unrelated modifications are introduced.

## 12. Acceptance Criteria
Task-level criteria AC-P01-T01 through AC-P01-T03 are defined in Section 6. Phase-level AC-P01-01: A visitor opens Shop, browses published catalog and product detail through Ocelot, and loads public media through the allowlisted edge route. Empty/error states are correct, builds/tests pass, and Admin remains a separate shell.

## 13. Final Report
Report phase status, source evidence/discrepancies, changed files, test commands/results, demonstrated behavior, skipped/blocked checks, risks, assumptions and next gate. Separate verified facts from assumptions.

## 14. Human Approval Gate
Stop after this phase. Do not start the next phase, deploy or publish. Present the concrete result and wait for the exact command APPROVE MFE PHASE PHASE-01. Silence or approval of another package does not satisfy this gate.
