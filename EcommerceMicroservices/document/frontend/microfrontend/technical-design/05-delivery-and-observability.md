# Delivery and Observability

## Build and release

CI validates formatting, type checking, unit/component tests, dependency boundaries, production build, dependency audit and paired-baseline references. Build Shop and Admin separately. Publish immutable artifacts and retain the prior stable artifact for rollback. Do not enable runtime remotes until Phase 07 is accepted.

At runtime, pin remote versions in a reviewed manifest. Validate compatibility range and integrity metadata before loading. If a remote is missing or incompatible, keep the shell usable and show a controlled fallback. Roll back by restoring the known-good manifest/artifact pointer.

## Performance and accessibility

Meet PRD NFR-07: responsive Shop journeys, keyboard navigation, labeled fields and understandable errors. Measure route loading, JavaScript transfer, Web Vitals and API duration by experience. This baseline approves no new numeric performance threshold; use the reviewed PRD load profile and do not infer the 100-million concurrent-user assumption as a frontend target.

## Observability

Propagate a correlation/trace ID from browser through Ocelot to service calls. Record frontend route, shell/remote version, request outcome and duration without credentials, PII or payment details. Dashboard remote-load failures, JS errors, API error rate/latency, checkout journey failures and authorization denials.

## Recovery

Health checks distinguish shell/static delivery from gateway and domain dependencies. Catalog read failures have a retry path; checkout command outcomes are resolved by reading authoritative state before retry. Roll back frontend artifacts independently while preserving API compatibility and service-owned data.