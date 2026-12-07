# Security and Authentication

## Authentication readiness — ADR-MFE-010 Deferred
No BFF or server-side BFF session is part of this architecture. Phase 01 exposes anonymous public catalog only. Admin shell remains a foundation with no privileged API exposed.
Retain OIDC Authorization Code + PKCE as the intended direction. Before Phase 02, verify Identity support and approve public-client registration, issuer/audience, redirect/logout URLs, token acquisition/storage/renewal/expiry and the gateway/API validation model. Do not implement a client secret in React or assume a refresh-token or cookie-session capability.
Do not persist access/refresh tokens in localStorage/sessionStorage or log credentials. The concrete client authentication lifecycle remains a prerequisite for protected features, not an invented Phase 01 implementation.

## Authorization
The owning API enforces resource permissions on every request. Frontend permission visibility is only UX. Product Admin uses Product.API CatalogAdmin permissions and requires a verified identity flow before integration.
Ocelot allowlists only the Phase 01 public GET routes. Never add a wildcard service proxy or expose /internal. Gateway validation, when introduced, supplements service authorization.
Admin MFA remains a PRD requirement to verify against the provider before production.

## Browser protections
Use HTTPS, restrictive CSP, redirect validation and secret-free runtime configuration. CSRF measures depend on the authentication mechanism approved before Phase 02; do not prescribe nonexistent BFF cookie mutations. Identity-provider cookies are distinct from an application BFF session.

## CORS and media
Same-origin browser calls go through Ocelot. Cross-origin access requires exact approved origins at the browser-facing edge. Product.API's empty default CORS list does not block gateway server-to-server requests. Garage staging requires its own exact-origin CORS approval for later direct PUT. Never send Garage credentials to the browser or log presigned query strings.

## Verification
Phase 01 checks public route allowlisting, internal/Admin route denial, CSP/configuration and secret redaction. Phase 02 must validate login/logout, token expiry/renewal, ownership, insufficient permissions, redirect validation and applicable CSRF controls before protected features can be accepted.
