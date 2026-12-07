# PHASE-04 — Checkout

## 1. Context
Implement this EcommerceMicroservices phase under the accepted staged Microfrontend architecture. This prompt does not itself prove phase approval.

## 2. Source of Truth
Read document/frontend/microfrontend/README.md, the architecture decision log, relevant technical-design docs, the roadmap, this prompt, then the owning service source/contracts. Approved baseline outranks proposals. Source evidence exposes discrepancies but does not silently amend the baseline.

## 3. Objective
Deliver server-authoritative checkout totals, safe order initiation and payment handoff.

## 4. Preconditions
**Phase inputs:** Baseline, phase-specific source/contracts and environment stated below, plus accepted artifacts/evidence from the previous phase.
Ordering/Saga, Inventory, Customer, Shipping/Tax and Payment contracts/runtime exist. Checkout, hold/expiry and late-payment rules are Approved. Stop if any mandatory dependency/decision is missing.
- APPROVE MFE BASELINE has been recorded.
- The previous phase, if any, was explicitly accepted.
- Required decisions are Approved and required dependencies are Available. Otherwise report evidence and stop dependent work.

## 5. Repository Assessment
Before editing, inspect git status, applicable instructions, exact source/contracts, tests, build/deploy topology and dependency availability. Preserve existing caller changes. Compose entries and image names are not source contracts. Report discrepancies and stop affected work for approval.

## 6. Scope
**Tasks:** TASK-P04-01, TASK-P04-02, TASK-P04-03
Implement quote/review, address/shipping/tax confirmation, idempotent initiate command, stock-hold response and hosted-payment journey through Ocelot.

## 7. Out of Scope
Browser never calculates authoritative price/tax/shipping, reserves stock, decides order state or handles card data. Do not infer payment success from redirect alone.
- Later phases or unrelated services, schemas, API/events or PRD features.
- Bypassing gateway, browser access to internal APIs, changing Approved decisions, unapproved origins or production deployment.
- Inventing behavior for unavailable services or claiming unrun checks passed.

## 8. Implementation Instructions
Render server quote/expiry; require confirmation for changed SKU, price, shipping or tax. Resolve command timeout by reading authoritative status before retry.
- Deliver one end-to-end vertical slice before broadening coverage.
- Follow Approved decisions and verified service contracts. Domain rules and resource authorization remain in owning APIs.
- Use same-origin service API routes through Ocelot and typed DTO mapping; keep module boundaries explicit.
- Stop and submit a discrepancy/change request if implementation needs a different API, technology or phase boundary.

## 9. Testing Requirements
Test changed price/stock, reservation compensation, idempotent retry, dependency timeout, untrusted payment return, duplicate/late webhook and unavailable checkout.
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
AC-P04-01: Buyer receives a server quote, confirms changes, starts one logical checkout and sees authoritative pending/success/failure. No payment starts without confirmed totals and stock.

## 13. Final Report
Report phase status, source evidence/discrepancies, changed files, test commands/results, demonstrated behavior, skipped/blocked checks, risks, assumptions and next gate. Separate verified facts from assumptions.

## 14. Human Approval Gate
Stop after this phase. Do not start the next phase, deploy or publish. Present the concrete result and wait for the exact command APPROVE MFE PHASE PHASE-04. Silence or approval of another package does not satisfy this gate.