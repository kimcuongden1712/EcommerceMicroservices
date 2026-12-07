# Implementation Roadmap

**Gate rule:** Start a later phase only after the prior phase passes its Acceptance Criteria and the user issues APPROVE MFE PHASE <id>. A missing backend dependency is a blocker, not permission to invent a substitute contract.

**Current Phase 01 evidence:** [Task outcomes, real Product blockers and proposed remediation](02-phase-01-evidence.md). TASK-P01-01 Done; TASK-P01-02 Done; TASK-P01-03 Done. Phase 01 Review; human acceptance pending.

| Phase | Vertical slice and verifiable output | Dependencies / entry conditions |
|---|---|---|
| [PHASE-01 Product platform](../agent-prompts/phase-01-product-platform.md) | Nx workspace, Shop/Admin shell foundations, shared packages, Ocelot gateway; real public Catalog MFE calls Product.API through the chain. | Product.API source/contracts; baseline accepted; ADR-MFE-016 Approved. Gateway source is absent; addition to this phase is approved. |
| [PHASE-02 Account and Product Admin](../agent-prompts/phase-02-account.md) | Account/profile slice; authenticated Product Admin catalog and image workflow where supported. | Identity and Customer runtime/contracts verified; ADR-MFE-010 verified/approved before auth code; exact origins and Garage CORS approved for browser upload. |
| [PHASE-03 Basket](../agent-prompts/phase-03-basket.md) | Authenticated Buyer reads and changes basket; availability has defined unknown/error behavior. | Basket and Inventory source/contracts; Product SKU contract. |
| [PHASE-04 Checkout](../agent-prompts/phase-04-checkout.md) | Server quote, address/shipping/tax confirmation, idempotent order initiation, stock hold and payment journey. | Ordering/Saga, Inventory, Customer, Payment/Shipping contracts and approved checkout rules. |
| [PHASE-05 Orders](../agent-prompts/phase-05-orders.md) | Buyer history/detail and tracking with authorization and safe retry/read behavior. | Ordering and Shipping contracts; Payment state mapping. |
| [PHASE-06 Admin operations](../agent-prompts/phase-06-admin-operations.md) | Inventory adjustment and order/shipping/refund operations with role gates and audit visibility. | Inventory, Ordering, Payment and Shipping contracts; Identity permissions and operational decisions. |
| [PHASE-07 Runtime independence](../agent-prompts/phase-07-runtime-independence.md) | Deploy selected remotes independently with version pinning, fallback, rollback, telemetry and compatibility checks demonstrated. | Accepted preceding slices; approved manifest/release design and CI environment. |

## Task and acceptance register

- PHASE-01 — TASK-P01-01: Create frontend workspace and shell foundations; TASK-P01-02: Implement Ocelot gateway and Product API routing; TASK-P01-03: Deliver public Product catalog vertical slice. AC-P01-01: published catalog/detail/media work through the approved edge chain; errors and internal-route protection are verified. Full task definitions and statuses live in the linked Phase 01 prompt.
- PHASE-02 — TASK-P02-01: Identity session; TASK-P02-02: Customer profile/address; TASK-P02-03: Product Admin and image workflow. AC-P02-01: verified users and authorized Admin complete their journeys; unauthorized calls fail.
- PHASE-03 — TASK-P03-01: Basket operations; TASK-P03-02: Product/Inventory validation; TASK-P03-03: failure/retry verification. AC-P03-01: Buyer changes only their basket and Inventory failure never creates a false stock claim.
- PHASE-04 — TASK-P04-01: server quote/review; TASK-P04-02: idempotent checkout/payment handoff; TASK-P04-03: retry/recovery verification. AC-P04-01: one logical checkout uses authoritative totals and stock/payment states.
- PHASE-05 — TASK-P05-01: order history/detail; TASK-P05-02: snapshots/status/tracking; TASK-P05-03: ownership/failure verification. AC-P05-01: Buyer sees only their server-owned orders and states.
- PHASE-06 — TASK-P06-01: Inventory administration; TASK-P06-02: Order operations; TASK-P06-03: role/audit/recovery tests. AC-P06-01: permitted actions are auditable and retries cannot duplicate effects.
- PHASE-07 — TASK-P07-01: versioned remotes; TASK-P07-02: manifest/fallback/rollback; TASK-P07-03: independent release verification. AC-P07-01: selected remotes deploy independently while shells survive remote failure.

Task definitions and status are maintained in the linked phase prompts. Use only Not Start, In-progress, Review and Done; update both language copies together.

## Phase entry/exit protocol

Before implementation, inspect the exact phase inputs and current source. Confirm preconditions, produce a plan and mark every dependency Available, Pending or Blocked with evidence. Stop for baseline/API/scope discrepancies. During work, deliver a running vertical slice and phase tests. At exit, report changed files, tests, observed behavior, skipped checks and unresolved dependencies; wait for explicit phase approval.

## Phase acceptance baseline

In addition to phase-specific criteria, verify mobile/keyboard journeys, error and loading states, server-owned business decisions, authorization at the owning service, correlation propagation and no secret leakage. Mark unavailable external/runtime tests SKIPPED or BLOCKED, never PASS. Update both English and Vietnamese documents with matching identifiers.
