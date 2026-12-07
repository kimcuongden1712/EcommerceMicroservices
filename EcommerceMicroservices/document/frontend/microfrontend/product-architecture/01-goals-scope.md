# Product & Architecture — Goals and Scope

**Document status:** Approved direction; release scope remains governed by PRD and phase gates.
**Baseline version:** 0.1

## Goals

Deliver an independently evolvable frontend for existing EcommerceMicroservices capabilities through stable, versioned experience boundaries. Preserve service-owned business rules, authorization and data ownership. Start with a verifiable Product vertical slice, then add experiences only when backend dependencies are evidenced.

## In scope

- Responsive Shop and Admin web applications with separate shells and route/security boundaries.
- React and TypeScript modules organized by customer journey and operational capability.
- Nx monorepo and Webpack 5 Module Federation, with staged adoption of runtime remotes.
- Ocelot public edge routing to microservices. Phase 01 includes gateway implementation because its referenced source is absent.
- Product catalog frontend integration first; privileged Product administration is subject to Identity verification.
- Shared UI foundations, API client conventions, authentication adapter, error handling, observability and phase-specific tests.
- English experience for the US launch as stated in the current PRD.

## Out of scope

- Changing backend service ownership, database schemas, RabbitMQ event semantics or Product API v1.
- Implementing missing business services as part of frontend phases.
- Direct browser access to service databases, internal endpoints or RabbitMQ.
- New capabilities excluded by the PRD, such as guest checkout, international shipping, wishlist, reviews, social login, CMS, analytics dashboards or Flutter.
- Production upload CORS until actual frontend origins and Garage policy are approved.

## Success criteria

- Each accepted phase demonstrates its vertical slice through the approved gateway and service contracts.
- Buyer/Admin authorization is enforced by backend services; frontend visibility is not an authorization boundary.
- Remote or backend failure has a usable error state and traceable telemetry.
- No phase is called production-ready while a required service, Identity flow, origin or operating control remains unverified.
- English and Vietnamese baseline pairs carry matching stable identifiers and are reviewed together.