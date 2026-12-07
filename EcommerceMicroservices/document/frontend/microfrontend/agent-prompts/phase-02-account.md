# PHASE-02 — Account and Product Administration

## 1. Context
Implement this EcommerceMicroservices phase under the accepted staged Microfrontend architecture. This prompt does not itself prove phase approval.

## 2. Source of Truth
Read document/frontend/microfrontend/README.md, the architecture decision log, relevant technical-design docs, the roadmap, this prompt, then the owning service source/contracts. Approved baseline outranks proposals. Source evidence exposes discrepancies but does not silently amend the baseline.

## 3. Objective
Deliver account/profile and Product catalog administration without changing Identity or Product API contracts.

## 4. Preconditions
ADR-MFE-010 must be verified and approved before auth code: public-client registration, issuer/audience, redirects/logout, token acquisition/storage/renewal/expiry and gateway/API validation. Do not assume a BFF session or a client secret in React.
**Phase inputs:** Baseline, phase-specific source/contracts and environment stated below, plus accepted artifacts/evidence from the previous phase.
Verify Identity and Customer source/runtime, issuer, audience, permissions and test environment. Product admin/image endpoints exist. Confirm exact origins and Garage staging CORS before browser direct-upload E2E; otherwise stop dependent work.
- APPROVE MFE BASELINE has been recorded.
- The previous phase, if any, was explicitly accepted.
- Required decisions are Approved and required dependencies are Available. Otherwise report evidence and stop dependent work.

## 5. Repository Assessment
Before editing, inspect git status, applicable instructions, exact source/contracts, tests, build/deploy topology and dependency availability. Preserve existing caller changes. Compose entries and image names are not source contracts. Report discrepancies and stop affected work for approval.

## 6. Scope
**Tasks:** TASK-P02-01, TASK-P02-02, TASK-P02-03
Implement Account MFE sign-in/session, profile and address against verified service contracts through Ocelot; implement Catalog Admin category/product/variant CRUD and image lifecycle; honor Product permissions and If-Match.

## 7. Out of Scope
No guessed Identity behavior, admin bypass, direct database access, unapproved CORS or Product v1 changes. Stop Admin integration without provider/permission evidence.
- Later phases or unrelated services, schemas, API/events or PRD features.
- Bypassing gateway, browser access to internal APIs, changing Approved decisions, unapproved origins or production deployment.
- Inventing behavior for unavailable services or claiming unrun checks passed.

## 8. Implementation Instructions
Use verified Identity protocol through Ocelot and enforce privileged commands at Product.API. Respect ETag, ProblemDetails, upload state and short-lived Garage URLs. Never log signed query strings.
- Deliver one end-to-end vertical slice before broadening coverage.
- Follow Approved decisions and verified service contracts. Domain rules and resource authorization remain in owning APIs.
- Use same-origin service API routes through Ocelot and typed DTO mapping; keep module boundaries explicit.
- Stop and submit a discrepancy/change request if implementation needs a different API, technology or phase boundary.

## 9. Testing Requirements
Test session lifecycle, account ownership, permission denial, stale ETag, validation/conflict, upload-ready/rejected/expired states, gallery ordering and approved-origin upload.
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
AC-P02-01: Verified users complete account flows; authorized Admin manages Product data/images via Ocelot and Product.API; unauthorized requests fail. Direct upload passes only with approved origins, otherwise remains pending.

## 13. Final Report
Report phase status, source evidence/discrepancies, changed files, test commands/results, demonstrated behavior, skipped/blocked checks, risks, assumptions and next gate. Separate verified facts from assumptions.

## 14. Human Approval Gate
Stop after this phase. Do not start the next phase, deploy or publish. Present the concrete result and wait for the exact command APPROVE MFE PHASE PHASE-02. Silence or approval of another package does not satisfy this gate.