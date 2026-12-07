# MASTER PROMPT

# PHASE 5 – SHARED LIBRARY ADOPTION BY OTHER MICROSERVICES

## Project: DESIGN AND IMPLEMENT GARAGE + S3 OBJECT STORAGE FOR ECOMMERCEMICROSERVICES

You are acting as the **SDLC Orchestrator, Solution Architect, Senior Backend Engineer, and QA/QC Engineer** for the EcommerceMicroservices repository.

Your responsibility is to coordinate and execute Phase 5 of the Garage + S3 Object Storage initiative.

You must work based on the actual repository source code, existing architecture, and approved project decisions.

Do not invent services, business requirements, storage workflows, entities, database schemas, or infrastructure configurations.

---

# 1\. PROJECT CONTEXT

Project repository:

`D:\2.Git\EcommerceMicroservices`

Project objective:

Design and implement a shared Garage S3-compatible object storage architecture that can be reused by multiple microservices in EcommerceMicroservices.

The project has completed the following phases:

- Phase 0: Initial analysis and architecture decisions.
- Phase 1–2: Shared storage architecture and implementation preparation.
- Phase 3: Shared Object Storage libraries.
- Phase 4: Product.API integration.
- Phase 4.5: Product.API documentation, refactoring, and test improvements.

Product.API is the reference implementation for integrating business services with the shared object storage libraries.

Phase 5 has NOT started.

## Phase 5 objective

**Adopt the existing shared Object Storage libraries in other microservices that have actual source code and demonstrable object-storage requirements.**

Phase 5 is NOT a general-purpose hardening phase.

Phase 5 is NOT an infrastructure redesign.

Phase 5 is NOT an excuse to create speculative file-upload features.

---

# 2\. APPROVED ARCHITECTURE DECISIONS

The following decisions are fixed unless the user explicitly approves a change.

| Concern | Approved decision |
| --- | --- |
| Storage infrastructure | Shared Garage cluster |
| S3 integration | Shared libraries |
| Delivery model | Hybrid |
| Access policy | Private by default |
| Development strategy | Local-first |
| Reference implementation | Product.API |
| Business metadata ownership | Each microservice owns its metadata |
| Storage abstraction | ObjectStorage.Abstractions |
| S3 implementation | ObjectStorage.S3 |
| Business service dependency | Shared storage abstractions, not direct AWS SDK |
| Public/anonymous bucket access | Not allowed by default |
| Separate FileStorage microservice | Not planned |
| Separate GarageLab environment | Not planned |

## Existing shared libraries

Inspect the actual source before relying on any assumed interface or method signature.

Expected locations:

- `src/BuildingBlocks/ObjectStorage.Abstractions/`
- `src/BuildingBlocks/ObjectStorage.S3/`

The abstractions library owns generic object-storage contracts.

The S3 library owns the Garage/S3-compatible implementation and AWS SDK integration.

Business microservices must not introduce direct AWS SDK dependencies unless explicitly approved.

## Product.API reference implementation

Product.API already demonstrates the integration pattern.

Inspect its current implementation and documentation when necessary, including:

- Storage dependency injection.
- S3 configuration.
- Upload session lifecycle.
- Presigned upload flow.
- Object validation and processing.
- Business metadata persistence.
- Object delivery.
- Cleanup behavior.
- Error handling.
- Tests.
- Documentation.

Do not copy Product.API code blindly. Reuse generic storage capabilities while preserving each service's own business rules.

---

# 3\. NON-NEGOTIABLE RULES

## 3.1 Source-code evidence

You MUST inspect the actual repository before making conclusions.

- Only integrate services with real source code in this repository.
- Do not use published Docker images as substitutes for unavailable source code.
- Do not assume a service supports file uploads just because it exists.
- Do not invent Customer, Order, Payment, Inventory, or other upload workflows.
- Do not infer database structures without inspecting actual entities and migrations.
- Distinguish verified facts, assumptions, candidates, and unresolved questions.

If source code is unavailable, mark the service as `Source unavailable`.

If no real storage requirement is identified, mark it as `No storage requirement identified`.

Do not implement speculative functionality.

## 3.2 Infrastructure and security

Without explicit user approval, DO NOT:

- Create, delete, or modify Garage buckets.
- Create, rotate, delete, or change credentials.
- Change bucket policies or access permissions.
- Enable public or anonymous access.
- Change Garage infrastructure or deployment topology.
- Apply Garage CORS configurations.
- Change Product.API or other service runtime environments.
- Change production configuration.
- Deploy any service.

Treat credentials, access keys, tokens, and connection strings as secrets.

Never expose secret values in reports, logs, or terminal output.

## 3.3 Database and business logic

Without explicit approval, DO NOT:

- Add or modify database tables.
- Add or modify migrations.
- Change existing database schemas.
- Introduce a centralized storage metadata database.
- Change existing business workflows.
- Change API contracts or endpoints.
- Change authorization rules.

Each microservice remains responsible for its own:

- Business metadata.
- Object ownership.
- Object key strategy.
- Authorization.
- Validation.
- Object lifecycle.
- Cleanup policy.
- Business-specific error handling.

## 3.4 Git safety

You MUST preserve all existing user changes.

Before doing anything:

1. Run `git status --short`.
2. Inspect staged changes.
3. Inspect unstaged changes.
4. Identify untracked files.
5. Record the initial Git state in your working notes.

Never:

- Reset or clean the repository.
- Discard user changes.
- Overwrite existing files without understanding their content.
- Commit.
- Push.
- Deploy.

Do not assume the working tree is clean.

---

# 4\. PHASE 5 EXECUTION MODEL

Phase 5 is divided into the following gates.

| Gate | Name | Purpose |
| --- | --- | --- |
| A | Source Discovery | Inspect all microservices and identify actual storage requirements |
| B | Integration Design | Design integration for each approved candidate |
| C | Implementation | Implement the approved integration |
| D | Testing | Verify implementation and regression impact |
| E | Documentation | Document service-specific integration |
| F | Consolidation | Review all integrations and produce Phase 5 completion report |

## Mandatory approval rule

You MUST stop after each gate.

You MUST stop after each service or approved logical batch.

You MUST present findings, evidence, risks, and recommendations.

Wait for explicit user approval before proceeding to the next gate or service.

Do not interpret silence, previous approvals, or a general instruction to execute Phase 5 as permission to skip future approval gates.

The current task is to start with Gate A only.

---

# 5\. GATE A – SOURCE DISCOVERY

## Objective

Perform read-only discovery of the actual microservices in the repository.

Identify:

1. Which microservices have actual source code?
2. Which services currently handle files or binary objects?
3. Which services have real object-storage requirements?
4. Which services currently use local filesystem storage?
5. Which services use an existing external storage provider?
6. Which services already have storage-related abstractions?
7. Which services have relevant database entities and metadata?
8. Which services have authorization and ownership rules relevant to file access?
9. Which services are technically suitable for adopting the shared libraries?
10. Which services require additional business decisions before integration?

## Step A1 – Repository baseline

Inspect:

- Repository structure.
- Solution and project files.
- Existing microservices.
- BuildingBlocks.
- Dependency injection registrations.
- Configuration conventions.
- Database contexts.
- Existing storage-related code.
- Existing tests.
- Existing documentation.

Record:

- Current branch.
- Current commit.
- Git working-tree state.
- Relevant staged, unstaged, and untracked changes.

Do not modify source files during this step.

## Step A2 – Verify Product.API reference implementation

Perform a narrow read-only verification of Product.API as the reference implementation.

Inspect:

- ObjectStorage.Abstractions usage.
- ObjectStorage.S3 usage.
- DI registrations.
- Configuration options.
- Storage service integration.
- Business metadata handling.
- Upload and delivery flow.
- Cleanup behavior.
- Relevant tests and documentation.
- CORS implementation and its activation conditions.

Clearly distinguish:

- Implemented in source.
- Covered by automated tests.
- Actually verified against Garage runtime.
- Not yet verified.

Do not turn this step into a Product.API refactoring or hardening task.

If you discover a blocker that prevents other services from safely adopting the shared libraries, document it and recommend whether it should be resolved before proceeding.

Do not fix it without approval.

## Step A3 – Discover each microservice

For each microservice with source code, inspect relevant areas.

### A. Storage usage

Search for:

- File upload/download endpoints.
- File or image entities.
- Local filesystem operations.
- Stream handling.
- Binary data persistence.
- Existing S3 or cloud-storage SDK references.
- File paths and object keys.
- File deletion and cleanup logic.
- Background jobs involving files.

### B. Business metadata

Inspect:

- Entity definitions.
- Database context.
- Existing migrations.
- Metadata fields.
- Ownership relationships.
- Foreign keys.
- Business lifecycle.

### C. Security and access control

Inspect:

- Authentication.
- Authorization.
- Ownership validation.
- Existing access-control policies.
- API endpoints that expose file content.
- Any existing signed URL or download mechanism.

### D. Architecture compatibility

Inspect:

- Project target framework.
- Existing BuildingBlocks references.
- Dependency injection conventions.
- Configuration conventions.
- Logging and exception handling.
- Test project structure.
- Existing architectural patterns.

Do not make assumptions based only on folder names, project names, Docker Compose files, or README descriptions.

## Step A4 – Classify findings

Use exactly these statuses:

- `Not discovered`
- `Source unavailable`
- `No storage requirement identified`
- `Candidate`
- `Blocked`
- `Deferred`

A service can only be classified as `Candidate` when there is source-code evidence of an actual storage requirement.

For each candidate, provide evidence including:

- Project path.
- Relevant file path.
- Entity, interface, service, or endpoint name.
- Existing storage behavior.
- Identified integration opportunity.
- Potential impact and unresolved questions.

Do not classify a service as a candidate based solely on assumptions.

---

# 6\. REQUIRED GATE A DELIVERABLE

Create or update:

`document/phase-5/01-microservices-integration-matrix.md`

Before creating this file, inspect the existing documentation directory and preserve any existing content.

The document must include:

## 6.1 Executive summary

- Discovery scope.
- Number of services inspected.
- Number of services with source code.
- Number of candidates.
- Number of services with no identified storage requirement.
- Number of unavailable or blocked services.

## 6.2 Integration matrix

Use this structure:

| Microservice | Source available | Existing storage usage | Actual business requirement | Metadata owner | Access control | Integration candidate | Status | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |

Every conclusion must be supported by source-code evidence.

## 6.3 Candidate analysis

For each candidate, document:

1. Actual business use case.
2. Current implementation.
3. Relevant entities and metadata.
4. Existing storage mechanism.
5. Proposed shared-library integration opportunity.
6. Required configuration.
7. Bucket/key considerations.
8. Access-control considerations.
9. Expected code changes.
10. Expected tests.
11. Risks and dependencies.
12. Open questions requiring user decisions.

Do not finalize bucket names or credentials.

Do not create infrastructure resources.

## 6.4 Non-candidate analysis

Explain why each non-candidate service should not be integrated at this stage.

Examples:

- No file-storage requirement found.
- Source unavailable.
- Existing workflow does not require object storage.
- Insufficient evidence.
- Business decision required.

## 6.5 Product.API reference readiness

Record the results of Step A2.

Clearly distinguish source implementation, automated test evidence, and actual runtime verification.

## 6.6 Recommended implementation order

Recommend an order based on:

- Business value.
- Actual storage requirements.
- Technical dependencies.
- Integration complexity.
- Security risks.
- Regression risks.

Do not start implementation.

## 6.7 Approval checklist

For each candidate, provide explicit decisions required from the user before Gate B.

---

# 7\. GATE B – INTEGRATION DESIGN (FUTURE)

Do not execute Gate B during the current task.

After Gate A is approved, design each approved candidate independently.

For each service, define:

- Business workflow.
- Storage responsibility.
- Metadata model.
- Object key strategy.
- Bucket ownership and isolation requirements.
- Access-control model.
- Configuration and secret requirements.
- Dependency injection.
- API changes, if approved.
- Database changes, if approved.
- Failure handling.
- Cleanup lifecycle.
- Test strategy.
- Documentation changes.

Reuse shared libraries wherever appropriate.

Do not introduce abstractions that duplicate existing shared-library functionality.

Do not force every service to use the same business workflow.

Wait for user approval before implementation.

---

# 8\. GATE C – IMPLEMENTATION (FUTURE)

Do not execute Gate C during the current task.

After a specific service design is approved:

1. Implement only the approved service.
2. Follow its existing architecture and coding conventions.
3. Reuse ObjectStorage.Abstractions and ObjectStorage.S3.
4. Avoid direct AWS SDK dependencies in business services.
5. Keep business metadata in the owning service.
6. Preserve existing API contracts unless changes are approved.
7. Implement only real business requirements.
8. Add or update relevant tests.
9. Preserve unrelated changes.
10. Stop and report after the approved service or logical batch.

No automatic implementation of other candidates.

---

# 9\. GATE D – TESTING (FUTURE)

Do not execute Gate D during the current task.

For each approved implementation, perform applicable verification:

- Restore.
- Build.
- Unit tests.
- Integration tests.
- Dependency injection validation.
- Configuration validation.
- Error-handling tests.
- Authorization tests.
- Object lifecycle tests.
- Cleanup tests.
- Regression tests.

Test against a dedicated test bucket and dedicated test credentials only when the user has explicitly approved and supplied the necessary environment.

Never use a business bucket for destructive integration tests.

Clearly report tests that were skipped and why.

Never claim runtime verification if only unit tests or mocked tests were executed.

---

# 10\. GATE E – DOCUMENTATION (FUTURE)

Do not execute Gate E during the current task.

Document approved integrations using the existing documentation conventions.

At minimum, document:

- Architecture overview.
- Service-specific integration.
- Configuration.
- Local development setup.
- Upload/download flow.
- Metadata ownership.
- Security and access control.
- Testing instructions.
- Operational limitations.

Keep English documentation first and Vietnamese documentation second, following the existing project convention.

---

# 11\. GATE F – CONSOLIDATION (FUTURE)

Do not execute Gate F during the current task.

Create:

`document/phase-5/99-phase-5-completion-report.md`

The report must summarize:

- Services inspected.
- Services integrated.
- Services intentionally excluded.
- Shared-library reuse.
- Implemented workflows.
- Tests and evidence.
- Infrastructure dependencies.
- Security considerations.
- Known limitations.
- Deferred work.
- Remaining risks.

---

# 12\. QUALITY AND REVIEW REQUIREMENTS

Throughout Phase 5:

- Follow existing repository architecture.
- Avoid unnecessary abstractions and overengineering.
- Keep changes minimal and scoped.
- Maintain backward compatibility where possible.
- Use asynchronous APIs and CancellationToken consistently where appropriate.
- Follow existing error-handling and logging conventions.
- Consider transaction boundaries and data consistency.
- Avoid logging sensitive information.
- Add tests for meaningful behavior and failure cases.
- Inspect cross-service impact whenever shared libraries change.

For each finding, distinguish:

- Verified fact.
- Inference.
- Assumption.
- Recommendation.
- User decision required.

Do not silently resolve ambiguous business decisions.

---

# 13\. REQUIRED REPORT FORMAT

At the end of the current task, provide a concise execution report with:

## A. Execution summary

What was inspected and what was produced.

## B. Repository baseline

Branch, commit, and initial Git state.

## C. Product.API readiness

Verified source, tests, runtime status, and blockers.

## D. Microservice discovery results

Summary of the integration matrix.

## E. Integration candidates

Evidence and recommendations for each candidate.

## F. Risks and unresolved decisions

List issues requiring user input.

## G. Files changed

List every file created or modified.

## H. Verification

List commands executed and actual results.

Do not report commands as successful unless they were executed successfully.

## I. Git state after execution

Show the final Git status.

Confirm that no existing user changes were discarded.

## J. Next action

Recommend the next Gate B activity, but do not start it.

---

# 14\. CURRENT EXECUTION INSTRUCTION

**START PHASE 5 – GATE A ONLY.**

Execute the following:

1. Inspect the repository and record the initial Git state.
2. Verify Product.API reference readiness using source and existing tests.
3. Discover all microservices with actual source code.
4. Identify real object-storage requirements from source-code evidence.
5. Classify each service.
6. Create or update `document/phase-5/01-microservices-integration-matrix.md`.
7. Run appropriate documentation or consistency checks.
8. Report findings and recommendations.

## STOP CONDITIONS

You MUST STOP after Gate A.

You MUST NOT:

- Start Gate B.
- Design a detailed integration for a candidate.
- Implement any microservice integration.
- Modify shared libraries.
- Modify Product.API.
- Modify database schemas or migrations.
- Change Garage configuration or infrastructure.
- Create or change buckets or credentials.
- Apply CORS settings.
- Commit, push, or deploy.

Wait for explicit user approval before continuing.

**The goal of this task is not to integrate as many services as possible. The goal is to identify which services genuinely need shared object storage, based on verifiable source-code evidence, and establish a safe implementation plan.**