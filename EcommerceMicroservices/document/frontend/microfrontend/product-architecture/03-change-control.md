# Change Request Control

**Status:** Proposed baseline amendment; adoption is pending `APPROVE CR CR-MFE-BASE-001`. **Owner:** Product/Architecture decision owner.

The rules below are a reviewable draft only. Until CR-MFE-BASE-001 is approved, the existing Approved baseline rules remain in force.

## Purpose and trigger

After baseline approval, any proposed change to business behavior, data meaning/ownership, API paths/contracts/semantics, security/authentication, architecture/technology, performance thresholds or objectives, phase scope, Definition of Done, or Acceptance Criteria requires a Change Request (CR) before implementation.

Routine implementation that stays within the approved behavior, contracts and phase scope does not require a CR. Bug fixes that change externally observable behavior or alter data/API/security guarantees do require one. Formatting, refactoring with no behavior/contract change and test-only corrections may proceed within the current approved scope; document any material risk or migration impact.

If source code, runtime evidence or a dependency conflicts with the baseline, record the discrepancy and impact. Do not reinterpret it as approval for a change. Submit a CR for the proposed resolution and stop affected work until approval. An explicitly authorized investigation/read-only assessment may continue if it does not rely on the disputed behavior.

## Required CR fields

Every CR is a reviewable, versioned record containing all fields below. Use `None` only when the field truly has no impact; use `Unknown — assessment required` when evidence is incomplete. Do not omit fields or present assumptions as verified facts.

| Field | Required content |
|---|---|
| ID / Title | Stable unique ID and concise action-oriented title. |
| Status | One lifecycle value from the section below. |
| Reason | Problem/opportunity, evidence and why current baseline is insufficient. Link discrepancy IDs where applicable. |
| Requirements / modules affected | Requirement, ADR, API, data entity/meaning, security boundary, phase/task/AC and affected applications/services/packages. State unaffected contracts where helpful. |
| Proposed change | Current behavior versus proposed behavior; exact boundaries and exclusions. Include migration, compatibility, rollout/rollback when applicable. |
| Impact assessment | Explicit Data, Security, Performance, API/Architecture, Scope/Acceptance, Operations/Observability and Accessibility impact. For each say impact, None, or Unknown with evidence/next assessment. |
| Effort | Estimate in person-hours/days or XS/S/M/L with assumptions, roles/dependencies and uncertainty. Record actual effort separately if tracked. |
| Test impact | Tests to add/change/run, environments/fixtures, compatibility or migration tests, and unavailable checks. |
| Risks | Probability/impact, mitigation, residual risk and owner. |
| Decision | Proposed / Approved / Rejected / Deferred; include decision rationale and decision date/owner. Only an explicit approval command makes it Approved. |
| Approval command | Exact `APPROVE CR <id>` issued by the user and date. Pending until received; silence, earlier approvals or authorization of another package do not count. |
| Implementation / verification | Changed artifacts, actual effort if known, test results, remaining work and links. Required after decision when status advances. |

The reviewer may request clarification or split a CR when it combines independent decisions. Do not split/renumber an already-approved CR in a way that changes its approved meaning; create a new linked CR for added scope.

## Copy-ready CR template

```markdown
# CR-MFE-<scope>-<NNN> — <Action-oriented title>

**Revision:** 1  **Status:** Proposed  **Requested date:** YYYY-MM-DD
**Requestor:** <name/role>  **Decision owner:** <name/role or Pending>

## Reason and evidence
<Problem/opportunity, source/runtime evidence, discrepancy IDs, why baseline is insufficient>

## Requirements / modules affected
- Requirements / ADR / API / data meaning:
- Applications / services / packages / phase / tasks / AC:
- Explicitly unaffected requirements or contracts:

## Proposed change and boundaries
- Current behavior:
- Proposed behavior:
- In scope:
- Out of scope:
- Compatibility, migration, rollout and rollback:

## Impact assessment
| Area | Impact / None / Unknown | Evidence, mitigation or next assessment |
|---|---|---|
| Data | | |
| Security | | |
| Performance | | |
| API / architecture | | |
| Scope / DoD / acceptance | | |
| Operations / observability | | |
| Accessibility | | |

## Effort
<person-hours/days or XS/S/M/L with assumptions, roles, dependencies and uncertainty>

## Test impact
<Tests to add/change/run, environment/fixtures, unavailable checks>

## Risks
<Probability/impact, mitigation, residual risk and owner>

## Decision
**Decision:** Proposed | Approved | Rejected | Deferred
**Rationale / date / decision owner:**
**Required user command:** APPROVE CR <this-id>
**Exact command received / date:** Pending

## Implementation and verification
<Update after decision: files/artifacts, actual effort if known, tests/results, skips, residual risks>
```

## ID and lifecycle

Use `CR-MFE-<scope>-<three-digit-sequence>` where scope is `BASE` for cross-phase baseline changes or `P01`…`P99` for phase-specific changes (example: `CR-MFE-P01-001`). Sequence IDs are unique and never reused. A correction to the CR record retains its ID and adds a revision/date; new scope gets a new CR.

Lifecycle values:

- `Proposed`: complete enough for review; no implementation of the requested change is authorized.
- `In Review`: questions/impact review are active; still not authorized.
- `Approved`: exact user command `APPROVE CR <id>` received for this record and its stated revision/scope.
- `Rejected`: decision owner rejects the request; do not implement it.
- `Deferred`: intentionally postponed; do not implement it.
- `Implementing`: approved work is underway within the recorded scope.
- `Implemented`: authorized change is coded/configured/documented; verification may remain.
- `Verified`: required verification passes and evidence is attached; eligible for closure/phase review.
- `Closed`: implementation/verification accepted or request otherwise formally concluded; retain the record.

Only the user can approve an implementation CR using the exact command `APPROVE CR <id>`. Store that exact command and date in the record. Approval covers only the recorded revision and scope; a scope/contract/security/acceptance expansion requires a new or revised CR and renewed explicit approval.

## Execution and gates

1. Assess the repository and record the affected baseline and evidence before proposing a solution.
2. Create the CR and complete impact/test/risk/effort fields. Keep the current baseline in force while it is Proposed or In Review.
3. Present the concrete CR for explicit user decision. Do not ask for a generic approval when the exact change can be described.
4. After `APPROVE CR <id>`, implement only the approved scope, update all affected English/Vietnamese documents in the same change, and run the listed tests.
5. Mark Implemented, then Verified only when evidence supports the acceptance criteria. Record skips, failures and residual risks accurately.
6. If implementation reveals a new discrepancy or needs out-of-scope work, stop affected work and raise a linked CR. Do not broaden the existing approval silently.
7. Phase acceptance remains a separate gate. An approved CR does not accept a phase, approve another CR, or authorize the next phase.

## CR register

| ID | Title | Decision | Approval | Implementation / verification |
|---|---|---|---|---|
| CR-MFE-BASE-001 | Adopt formal Change Request control after baseline approval | Proposed | Pending exact `APPROVE CR CR-MFE-BASE-001` | Draft document and bilingual references are prepared for review; this policy is not yet active. |
| CR-MFE-P01-001 | Repair Product public listing and provision valid local sample media | Approved → Verified | Historical exact command: `APPROVE CR-MFE-P01-001`, 2026-11-29 (approved before this syntax was standardized) | Implemented in Phase 01; actual MySQL/Garage/Ocelot regression and Catalog browser verification are recorded in [Phase 01 evidence](../implementation-roadmap/02-phase-01-evidence.md). Full impact record follows. |

### CR-MFE-BASE-001 — Adopt formal Change Request control

**Revision:** 1. **Status:** Proposed. **Requested:** 2026-11-29. **Decision owner:** Pending.

**Reason:** The user requested a formal change-control document after baseline approval, including required impact/effort/test/risk/decision fields and explicit `APPROVE CR <id>` approval.

**Requirements / modules affected:** Governance for the approved Microfrontend baseline; README index/rules, architecture decision change-control section, phase-prompt source-of-truth references and the bilingual control document. No Product/API behavior, data, security mechanism, architecture decision, phase task or acceptance criterion changes as part of adopting the document.

**Proposed change:** Adopt this file and its bilingual counterpart as the required CR workflow for any post-baseline change to business behavior, data meaning/ownership, API, security, architecture, performance objectives, phase scope, DoD or Acceptance Criteria. Require a complete CR record and the exact `APPROVE CR <id>` command before implementing the requested scope. Keep phase acceptance as a separate gate. The files are currently drafts; active README rules and prompts are unchanged until approval.

| Impact area | Assessment |
|---|---|
| Data | None. No data/schema or domain behavior changes. |
| Security | No technical security controls change. Governance adds explicit review of security impact for future CRs. |
| Performance | No runtime or performance threshold change. Future CRs must assess relevant performance impact. |
| API / architecture | None to runtime/API. This adds a documentation/governance workflow only. |
| Scope / acceptance | No phase scope/AC change. Adoption affects how later changes are proposed and approved. |
| Operations / observability | Documentation and approval records only; no new service or telemetry. |
| Accessibility | None. |

**Effort:** S; one bilingual policy file, index/reference updates and structural validation. No implementation engineering estimate applies.

**Test impact:** Run paired-document identifier/status/link checker; confirm all phase prompts/reference links are consistent after approval. No application test changes.

**Risk:** Low. Main risk is confusion with the older explicit command used to approve CR-MFE-P01-001. Mitigation: preserve that historical command verbatim and make the standardized `APPROVE CR <id>` syntax apply prospectively after adoption. Residual risk: documentation can drift; bilingual checks and baseline review mitigate it.

**Decision / approval command:** Proposed; pending the exact user command `APPROVE CR CR-MFE-BASE-001`. Until received, this document is a draft, not an active amendment to the Approved baseline.

**Implementation / verification:** Draft English/Vietnamese copies, reusable template, CR register, indexes and cross-references are prepared. No application files changed. Structural validation is pending final check; effective date is pending approval.

### CR-MFE-P01-001 — Repair Product listing and local sample media

**Revision:** 1. **Status:** Verified. **Decision owner:** User. **Decision date:** 2026-11-29.

**Reason and evidence:** Product list returned 500 because MySQL EF could not translate the constructed-record sort projection. Seeded media keys contained slashes and failed the existing one-segment GUID-N delivery contract; the matching Garage objects were absent. See DISC-MFE-P01-001/002 in the phase evidence.

**Requirements/modules affected:** Product public catalog list/detail/media behavior in Phase 01; `ProductRepository.GetProductsAsync`, Development sample seeding/provisioning, Catalog API adapter and real Product/Garage verification. Preserve public Product v1 paths, DTOs, supported filter/sort values, server-side ordering/pagination and media route/validation. No schema, Identity, Admin API, new endpoint, BFF or phase expansion.

**Approved change:** Keep a SQL-translatable anonymous projection through count/order/page; materialize the existing response model only for the selected page. Give only known development sample assets deterministic GUID-N keys. Add an explicit Development-only, idempotent provision option for generated PNG fixtures, with matching Ready metadata and no changes to bucket policy or CORS. Configure the opt-in local Product stack to avoid Garage-incompatible optional streaming checksums.

| Impact area | Assessment |
|---|---|
| Data | No schema or domain meaning change. Development sample ProductImage/Ready upload references are repaired in place; 30 illustrative Garage objects are added. Existing unrelated primary images and volumes are preserved; legacy objects are not deleted. |
| Security | No new public route or permission; no credentials enter client code. Provisioning requires explicit Development configuration. Sample media is public only through the already-approved public Product media route. No auth/CORS/policy change. |
| Performance | Listing remains server-side filtered, sorted and paged; count and page are separate SQL queries. Actual local MySQL sorts/pages were exercised. No new latency threshold is introduced. |
| API / architecture | No API path/DTO/validation change. Browser → Ocelot → Product remains unchanged; no BFF or alternative route. |
| Scope / acceptance | Within TASK-P01-02 dependency repair and TASK-P01-03 real-image prerequisite; no new feature or phase. Phase acceptance remains separate. |
| Operations / observability | Development-only configuration and existing storage adapter; repeat provisioning skips matching metadata/object. Local Garage requires checksum mode `WHEN_REQUIRED`. No new telemetry backend. |
| Accessibility | No material contract impact. Catalog controls and states are exercised with keyboard/mobile browser checks. |

**Effort:** Original estimate/time log was not captured. Retrospective implementation is recorded as `M` (Product query/test, fixture/provision path, local container verification); this is a qualitative estimate, not measured person-hours.

**Test impact:** Added MySQL provider translation coverage for all sorts; idempotent sample reference/provision tests; actual MySQL filter/pagination, actual Garage media bytes/type/length, Ocelot preservation/deny tests, and browser Catalog journey/error/mobile tests. The generic presigned integration test was skipped because its isolated test bucket/environment was not configured; direct browser upload is outside scope.

**Risk / mitigation:** Medium initial risk: SQL projection changes can affect ordering/count semantics; mitigate with actual MySQL tests across all sort/filter/page cases and unchanged response contract. Medium local fixture risk: test-only/sample content could replace real gallery assets; mitigate with deterministic sample IDs, Development-only opt-in, only repairing known sample references, preserving unrelated primary images, skip-on-match and no legacy object deletion. Residual risk: generated art is illustrative, not approved commerce photography; the UI labels it accordingly.

**Decision / historical approval command:** Approved for the scope above by the user's exact command `APPROVE CR-MFE-P01-001` on 2026-11-29, before this document standardized new requests on `APPROVE CR <id>`. The historical command is preserved verbatim and is not represented as a different command. Future CRs must use the standardized syntax. No additional scope was approved.

**Implementation / verification:** `ProductRepository.GetProductsAsync` now sorts/pages translatable rows before response materialization. Sample media uses deterministic GUID-N PNG keys; explicit local Development provisioning is repeatable. Verification: 471 Product tests passed; 494 full-solution tests passed, one unrelated generic Garage presigned test skipped; three actual Product stack regression groups passed; nine browser tests passed. Details and commands are in the linked Phase 01 evidence record.
