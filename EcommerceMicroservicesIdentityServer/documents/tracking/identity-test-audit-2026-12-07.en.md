# Identity seed and claims test audit — 2026-12-07

[Tiếng Việt](identity-test-audit-2026-12-07.vi.md)

## Scope and baseline

The user authorized writing tests and waived No-Full-Code Rule for this request. The entire target is untracked in the workspace Git repository, so a reliable before/after diff for the latest edit is unavailable. Scope follows the open SeedUserData.cs and TestUsers.cs tabs and their immediate dependencies. Commerce and gateway projects were not changed or tested. There was no existing Identity Server test project; sibling Product.API.Tests established the xUnit v3/Moq style.

Reviewed target files: Persistence/SeedUserData.cs, Persistence/IdentitySeed.cs, Program.cs, Common/PermissionHelper.cs, Pages/TestUsers.cs, Extensions/EcommerceUserStore.cs, Extensions/IdentityProfileService.cs, Extensions/ServiceExtensions.cs, Extensions/HostingExtensions.cs, Infrastructure identity context, entity mappings, constants and repository interfaces. Paths without project prefixes refer to src/EcommerceMicroservices.IDP; infrastructure files live under src/EcommerceMicroservices.IDP.Infrastructure.

Affected flow: startup migration -> administrator seed -> role/claims -> permission catalog -> role-ID lookup -> profile claims. No endpoint source was edited. Account/permission endpoints and token issuance consume the resulting identity/permission data indirectly; live HTTP/OIDC behavior was not exercised.

## Source comparison and adaptations

Original files were read from D:/2.Git/tedu-microserivces.idp/src/TeduMicroservices.IDP: Persistence/SeedUserData.cs, Common/PermissionHelper.cs, Extensions/TeduUserStore.cs, Extensions/IdentityProfileService.cs and Pages/TestUsers.cs. The documented workspace-relative reference folder is absent; this external reference was read only. Seed now accepts IServiceProvider and creates an application scope rather than building another root provider. Role lookup still returns IDs. Profile callbacks add CancellationToken parameters for Duende 8; the implementation currently does not use those tokens. TestUsers now has two template users and typed address JSON, but AddTestUsers remains commented out. It is template data, not evidence of an active login path.

The target net10.0/Duende 8.0.11 compiled and executed with SDK 10.0.404. This establishes compatibility for the tested paths, not complete production/OIDC compatibility with the net8/Duende 7 reference.

## Added files and coverage

Under test/EcommerceMicroservices.IDP.Tests:

- PermissionHelperTests.cs: permission formatting including null/empty inputs (current join behavior), eight unique catalog entries and isolated collections.
- TestUsersTests.cs: distinct GUID subjects, typed Boolean/JSON claims, two users and isolated template collections.
- SeedUserDataTests.cs: create/role/claims IdentityResult failures, short-circuit behavior and missing dependency registration.
- SeedUserDataIntegrationTests.cs: repeatability with stable user ID/password hash, exact claims, role membership and permission relationships; preserved local profile; empty permission reseeding; password validation failure; database/query failures; unique-index rejection; permissions belonging to another role.
- EcommerceUserStoreIntegrationTests.cs: role IDs, no roles, another user's membership isolation and cancellation.
- IdentityProfileServiceTests.cs: factory claims, identity fields, joined role IDs, JSON permissions, empty collections, missing user, repository failure and active/inactive lookup.
- IdentityDatabaseFixture.cs: isolated in-memory SQLite database with real Identity managers, EF stores, indexes and relationships.

Added the test project to EcommerceMicroservicesIdentityServer.slnx and selected Microsoft.Testing.Platform in global.json, matching the installed xUnit v3 runner requirement on .NET 10. No application source or original reference file was changed.

SQLite fixture deviation: IdentityRoleClaim.Id is mapped to INTEGER only in a test subclass because production explicitly maps this generated numeric key to varchar(50), which SQLite cannot use with AUTOINCREMENT. The fixture calls the production model configuration first and preserves keys/indexes/relationships. It uses EnsureCreated, not production migrations. No credentials, signing keys, application configuration or external database are used by the fixtures.

## Executed verification

- Initial dotnet build --no-restore -v minimal: passed with cached outputs; 0 errors, 0 warnings reported for that incremental invocation.
- Sandbox restore failed with NuGet.ConfigurationDefaults / path1. Running outside the sandbox restored the new test project successfully. No machine configuration or global Git settings were changed.
- First executable suite: 19 passed, 7 failed due to SQLite AUTOINCREMENT mapping; the fixture adaptation above resolved those failures.
- Final command from the target directory: dotnet test --solution EcommerceMicroservicesIdentityServer.slnx --no-restore --verbosity minimal.
- Final result: 28 total, 28 passed, 0 failed, 0 skipped; exit code 0; reported duration 4s 924ms. All four projects built as part of this command. A prior full compilation emitted existing application nullability warnings; passing tests do not imply warning-free source.
- All Markdown files under documents have an .en.md/.vi.md counterpart; both audit reports and both board annotations are maintained together.

## Findings, required fixes and verdict

These findings are based on code inspection; the passing suite does not establish recovery from every partial startup failure.

| Severity | File:line | Finding / required follow-up |
|---|---|---|
| High | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:29 | Existing users skip role and claim repair. A failure after CreateAsync can leave an account permanently incomplete on retry. Define reconciliation and add recovery tests before T14 acceptance. |
| Medium | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:68 | Seed-if-empty skips missing catalog entries once any administrator permission exists. Define catalog reconciliation and test partial catalogs. |
| Medium | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:55 | AddClaimsAsync is synchronously blocked with Result; use await and verify asynchronous dependency exceptions when changing production behavior. |
| Medium | src/EcommerceMicroservices.IDP/Persistence/SeedUserData.cs:17 | Administrator credential is fixed in source. T14 requires private local credentials; move to explicit private configuration before accepting the task. No credential value is copied into this report or tests. |

Scoped code-review score: 7/10 — contracts 3/3 (reference contracts retained with explained version adaptations), correctness/negative cases 1/3 (partial-seed recovery gaps), boundaries 2/2 (reference and sibling sources preserved), evidence/explanation 1/2 (automated tests pass; SQL Server migrations, stored procedures and HTTP/OIDC remain unexecuted). A score never overrides an unmet DoD.

Verdict: automated test maintenance passes; T14 is not accepted as done. The board currently has only T01 done and T02 in-progress, so dependencies do not permit formally starting/reviewing T10/T14/T15. No roadmap task was started, reopened or completed by this audit; initial task review sections remain untouched. Required future evidence includes SQL Server migration-before-seed startup twice, correct stored-procedure permission reads, partial-failure recovery and end-to-end authentication/claims.
