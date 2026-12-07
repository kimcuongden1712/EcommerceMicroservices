# Architecture & Dependency Overview

The source is a layered modular identity provider, not a separate microservice for each project. Domain primitives, entities, EF and repositories coexist in Infrastructure. Host is the composition root; Presentation contains API controllers. TeduIdentityContext physically lives in Infrastructure although its namespace is TeduMicroservices.IDP.Persistence.

```text
Compile-time: A -> B means A references B
IDP Host -> Presentation -> Infrastructure
IDP Host ----------------> Infrastructure (composition; possibly transitive)
Infrastructure -X-> Host / Presentation

Runtime
Browser/API client -> IDP Host -> Controllers -> Repositories -> SQL Server
                          |                         ^
                          v                         |
                    Duende + Identity --------------+
                    ConfigurationDbContext
                    PersistedGrantDbContext
                    Application IdentityDbContext<User>

Gateway/Product -- token validation contract --> IDP
(no compile-time project reference required)
```

## Tech stack

| Component | Reference declarations | Target declarations |
|---|---|---|
| C# / ASP.NET Core | net8.0; MVC; Razor Pages | net10.0; Razor template |
| Duende IdentityServer | 7.0.8 | 8.0.11 |
| EF Core / Identity | 8.0.10; SQL Server | 10.0.15 |
| AutoMapper | 13.0.1 | 17.0.0 |
| Persistence | EF Core + Dapper | Package scaffold |
| Observability | Serilog; Elasticsearch; SQL health; Swagger | Partial extensions |
| Deployment | Docker Compose; SQL Server 2022 image | No Docker files inventoried |

These are observed file declarations, not claims of latest versions or compatibility. Installed SDK: 10.0.201. Source global.json requests SDK 7.0.0 with latestMajor roll-forward while projects target net8.0. T02 must resolve the chosen baseline using restore/build evidence.

## Patterns and data flows

- Repository + Unit of Work combine EF reads/writes with Dapper stored procedures. RepositoryManager exposes permission access.
- Host composes Dependency Injection; AutoMapper projects permission read models.
- ASP.NET Identity manages users/cookies/roles; Duende manages OAuth/OIDC resources/clients/grants.
- Custom UserStore returns role IDs. ProfileService follows user -> role IDs -> permissions -> claims.
- Config -> configuration seed -> SQL configuration store. Entity model -> migrations -> role seeds -> user/permission seeds. Procedure installation is separate.

## Existing target and integration gaps

Initial documentation baseline (2026-12-01): Host and package-only Infrastructure existed; Presentation was absent. T01 review later on 2026-12-01 confirmed all three projects and acyclic references, plus domain/persistence files in Infrastructure (functional completion not assessed). T01 re-review on 2026-12-02 passed the full solution build with --no-restore (0 errors, 4 warnings); T01 is done. Fresh restore still fails with the recorded path1 error and is an explicit T02 verification issue. Runtime and clean-environment reproducibility are not established. HostingExtensions currently uses in-memory stores and TestUsers. ServiceExtensions has commented persistent identity registration and stale Tedu migration assembly strings. Config uses ecommerce_microservices_*, extensions retain tedu_microservices_*, while the template handler expects api. Presence of these files is not evidence of completed authentication.

Sibling gateway/Product currently issue/validate local symmetric JWTs; Swagger uses microservices_* scopes. Do not claim automatic Duende integration. T27 documents migration contracts and executed evidence; sibling edits require explicit scope authorization.

Review source role-ID semantics, Identity key overrides, full-user serialization, Bearer-only role mutation, error condition precedence, seed provider construction, sample secrets/developer keys and unconfigured advanced pages. Record intentional improvements rather than reproduce defects. Do not copy secrets or signing material.

## Two-way sync

Every Markdown file under documents/ must have a same-directory .en.md/.vi.md counterpart. Neither language is subordinate. Immediately update both files, both task-board rows, dependencies, completion checks and review notes in the same change. Preserve IDs, status tokens, paths, commands and protocol identifiers. Check semantic equivalence, not word count. If interrupted, report and repair incomplete synchronization before further task work. This is an agent maintenance protocol, not an installed background sync service.
