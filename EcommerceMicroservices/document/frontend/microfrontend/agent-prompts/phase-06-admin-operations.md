# PHASE-06 — Admin Operations

## 1. Context
Implement this EcommerceMicroservices phase under the accepted staged Microfrontend architecture. This prompt does not itself prove phase approval.

## 2. Source of Truth
Read document/frontend/microfrontend/README.md, the architecture decision log, relevant technical-design docs, the roadmap, this prompt, then the owning service source/contracts. Approved baseline outranks proposals. Source evidence exposes discrepancies but does not silently amend the baseline.

## 3. Objective
Deliver authorized inventory and order operations with verified workflows and auditable outcomes.

## 4. Preconditions
**Phase inputs:** Baseline, phase-specific source/contracts and environment stated below, plus accepted artifacts/evidence from the previous phase.
Inventory, Ordering, Payment, Shipping and Identity permission/audit contracts and runtime exist. Operator roles and refund/cancellation policies are Approved.
- APPROVE MFE BASELINE has been recorded.
- The previous phase, if any, was explicitly accepted.
- Required decisions are Approved and required dependencies are Available. Otherwise report evidence and stop dependent work.

## 5. Repository Assessment
Before editing, inspect git status, applicable instructions, exact source/contracts, tests, build/deploy topology and dependency availability. Preserve existing caller changes. Compose entries and image names are not source contracts. Report discrepancies and stop affected work for approval.

## 6. Scope
**Tasks:** TASK-P06-01, TASK-P06-02, TASK-P06-03
Implement Inventory Admin and Order Operations MFE for approved stock adjustments, fulfillment, cancellation/refund and exception visibility through Ocelot.

## 7. Out of Scope
No privilege escalation, direct database edits, new roles, financial mutations outside approved workflows or destructive retry.
- Later phases or unrelated services, schemas, API/events or PRD features.
- Bypassing gateway, browser access to internal APIs, changing Approved decisions, unapproved origins or production deployment.
- Inventing behavior for unavailable services or claiming unrun checks passed.

## 8. Implementation Instructions
Display actor, time, reason and operation status from server. Treat payment/carrier timeouts as unresolved until reconciled.
- Deliver one end-to-end vertical slice before broadening coverage.
- Follow Approved decisions and verified service contracts. Domain rules and resource authorization remain in owning APIs.
- Use same-origin service API routes through Ocelot and typed DTO mapping; keep module boundaries explicit.
- Stop and submit a discrepancy/change request if implementation needs a different API, technology or phase boundary.

## 9. Testing Requirements
Test role matrix, cross-resource denial, duplicate operation, inventory contention, refund pending/failure, shipment timeout and audit correlation.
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
AC-P06-01: Authorized operators complete only permitted actions and see auditable results; retries cannot duplicate financial/stock/shipping effects. APIs deny unauthorized requests.

## 13. Final Report
Report phase status, source evidence/discrepancies, changed files, test commands/results, demonstrated behavior, skipped/blocked checks, risks, assumptions and next gate. Separate verified facts from assumptions.

## 14. Human Approval Gate
Stop after this phase. Do not start the next phase, deploy or publish. Present the concrete result and wait for the exact command APPROVE MFE PHASE PHASE-06. Silence or approval of another package does not satisfy this gate.