# Source Code Structure

## Workspace

Use an Nx workspace rooted at frontend/. Keep each application, remote and shared package buildable and testable by itself. Pin exact package versions and generator output in Phase 01 after compatibility checks.

    frontend/
      apps/
        shop-shell/
        admin-shell/
      remotes/
        catalog/
        account/
        basket/
        checkout/
        orders/
        catalog-admin/
        inventory-admin/
        order-operations/
      packages/
        ui/
        design-tokens/
        auth/
        api-client/
        contracts/
        observability/
        feature-flags/

## Gateway project

The gateway lives outside Nx at src/ApiGateways/OcelotApiGw/, matching the current Compose reference. Source is absent; assess authoritative source before adding it. Do not create BFF/ExperienceApis projects in the current scope. BFF is Deferred under ADR-MFE-009.
## Shell applications

Each shell contains bootstrap, routes, layouts, global styles, runtime configuration, error/loading boundaries and application-level tests. Shop routes public product pages and Buyer journeys. Admin routes operational tasks and requires an authenticated, authorized session. Shells consume only published package entry points and declared remote interfaces.

## Feature module

Organize a feature around its user-visible capability:

    src/
      routes/
      pages/
      components/
      api/
      model/
      state/
      hooks/
      tests/
      index.ts

The api folder contains feature-owned service API adapters through Ocelot and DTO mapping, never calls to internal service origins; multiple public service reads must still go through Ocelot. Model contains feature-local types and validation. State is local to the owning feature unless it is session/navigation state owned by a shell. index.ts exports the supported module interface. Avoid importing another feature's internal paths.

## Shared packages

- ui: accessible reusable presentation components; no domain-specific API calls.
- design-tokens: color, typography, spacing and responsive tokens.
- auth: session-facing interface and shell integration; no provider secrets.
- api-client: same-origin fetch, correlation, cancellation, ProblemDetails and retry policy.
- contracts: versioned frontend contract types and event names shared by frontend modules.
- observability: frontend error, performance and trace-context adapters.
- feature-flags: typed flag access with safe defaults.

Keep backend entities, database models and internal service DTOs out of shared frontend packages. Do not share application state by reaching into another MFE's store. Use a small typed event surface for cross-module UI notifications.