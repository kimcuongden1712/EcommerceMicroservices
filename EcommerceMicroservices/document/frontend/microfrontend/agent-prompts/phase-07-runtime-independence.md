# PHASE-07 — Runtime MFE Independence

## 1. Context
Implement this EcommerceMicroservices phase under the accepted staged Microfrontend architecture. This prompt does not itself prove phase approval.

## 2. Source of Truth
Read document/frontend/microfrontend/README.md, the architecture decision log, relevant technical-design docs, the roadmap, this prompt, then the owning service source/contracts. Approved baseline outranks proposals. Source evidence exposes discrepancies but does not silently amend the baseline.

## 3. Objective
Enable independently deployed stable remotes with compatibility, integrity, fallback and rollback demonstrated.

## 4. Preconditions
**Phase inputs:** Baseline, phase-specific source/contracts and environment stated below, plus accepted artifacts/evidence from the previous phase.
Applicable Phases 01-06 are accepted. ADR-MFE-014 and registry/manifest/release policy are Approved. CI/CD, CDN and rollback environment are available.
- APPROVE MFE BASELINE has been recorded.
- The previous phase, if any, was explicitly accepted.
- Required decisions are Approved and required dependencies are Available. Otherwise report evidence and stop dependent work.

## 5. Repository Assessment
Before editing, inspect git status, applicable instructions, exact source/contracts, tests, build/deploy topology and dependency availability. Preserve existing caller changes. Compose entries and image names are not source contracts. Report discrepancies and stop affected work for approval.

## 6. Scope
**Tasks:** TASK-P07-01, TASK-P07-02, TASK-P07-03
Select remotes by evidence, publish immutable versions, pin them in shell manifests, add compatibility/integrity checks, canary/rollback and telemetry.

## 7. Out of Scope
No big-bang migration, mutable unpinned URLs, incompatible React singleton versions, removal of stable fallback or independence for unaccepted modules.
- Later phases or unrelated services, schemas, API/events or PRD features.
- Bypassing gateway, browser access to internal APIs, changing Approved decisions, unapproved origins or production deployment.
- Inventing behavior for unavailable services or claiming unrun checks passed.

## 8. Implementation Instructions
Migrate one remote at a time. Keep the build-time path until runtime passes. Verify rollback restores the prior artifact under the approved design.
- Deliver one end-to-end vertical slice before broadening coverage.
- Follow Approved decisions and verified service contracts. Domain rules and resource authorization remain in owning APIs.
- Use same-origin service API routes through Ocelot and typed DTO mapping; keep module boundaries explicit.
- Stop and submit a discrepancy/change request if implementation needs a different API, technology or phase boundary.

## 9. Testing Requirements
Test missing/slow/invalid remote, shell incompatibility, integrity mismatch, canary, rollback, cache, telemetry and selected end-to-end journeys.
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
AC-P07-01: Selected remotes deploy/rollback independently, rejected remotes cannot execute, shell works during remote failure, and telemetry distinguishes incidents.

## 13. Final Report
Report phase status, source evidence/discrepancies, changed files, test commands/results, demonstrated behavior, skipped/blocked checks, risks, assumptions and next gate. Separate verified facts from assumptions.

## 14. Human Approval Gate
Stop after this phase. Do not start the next phase, deploy or publish. Present the concrete result and wait for the exact command APPROVE MFE PHASE PHASE-07. Silence or approval of another package does not satisfy this gate.