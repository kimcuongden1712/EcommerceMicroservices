# Source inventory and coverage

Snapshot 2026-12-01. Inventoried all 183 original files excluding generated/editor/version-control directories (.git/.vs/.idea/bin/obj/node_modules). Assets are classified by path, not copied; binary/private-key contents are excluded from teaching. An owner means inspect/rebuild or explicitly classify, never blindly copy. Designer/snapshot files are generated afresh. Original README and tooling metadata are context, not application requirements. Target baseline: 119 existing files, including template assets and keys, preserved.

| Path relative to original root | Owner |
|---|---|
| `.dockerignore` | [T26](../phases/phase-6/T26.en.md) |
| `.gitignore` | [T01](../phases/phase-1/T01.en.md) |
| `DatabaseScripts/Store Procedures/Create_Permission.sql` | [T09](../phases/phase-3/T09.en.md) |
| `DatabaseScripts/Store Procedures/Delete_Permission.sql` | [T09](../phases/phase-3/T09.en.md) |
| `DatabaseScripts/Store Procedures/Get_Permission_ByRoleId.sql` | [T09](../phases/phase-3/T09.en.md) |
| `DatabaseScripts/Store Procedures/idp_stores.sql` | [T09](../phases/phase-3/T09.en.md) |
| `DatabaseScripts/Store Procedures/Update_Permissions_ByRole.sql` | [T09](../phases/phase-3/T09.en.md) |
| `global.json` | [T02](../phases/phase-1/T02.en.md) |
| `README.md` | [T01](../phases/phase-1/T01.en.md) |
| `src/docker-compose.yml` | [T03](../phases/phase-1/T03.en.md) |
| `src/TeduMicroservices.IDP/appsettings.json` | [T03](../phases/phase-1/T03.en.md) |
| `src/TeduMicroservices.IDP/Common/PermissionHelper.cs` | [T14](../phases/phase-4/T14.en.md) |
| `src/TeduMicroservices.IDP/Common/SMTPEmailSetting.cs` | [T22](../phases/phase-5/T22.en.md) |
| `src/TeduMicroservices.IDP/Config.cs` | [T12](../phases/phase-4/T12.en.md) |
| `src/TeduMicroservices.IDP/Dockerfile` | [T26](../phases/phase-6/T26.en.md) |
| `src/TeduMicroservices.IDP/Extensions/CookiePolicyExtensions.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Extensions/ErrorWrappingMiddleware.cs` | [T24](../phases/phase-6/T24.en.md) |
| `src/TeduMicroservices.IDP/Extensions/HostingExtensions.cs` | [T03](../phases/phase-1/T03.en.md) |
| `src/TeduMicroservices.IDP/Extensions/IdentityProfileService.cs` | [T15](../phases/phase-4/T15.en.md) |
| `src/TeduMicroservices.IDP/Extensions/ServiceExtensions.cs` | [T10](../phases/phase-3/T10.en.md) |
| `src/TeduMicroservices.IDP/Extensions/TeduUserStore.cs` | [T10](../phases/phase-3/T10.en.md) |
| `src/TeduMicroservices.IDP/keys/is-signing-key-67D4F1C36E0AA7DC3D70BF7111E9AEF0.json` | [T26](../phases/phase-6/T26.en.md) |
| `src/TeduMicroservices.IDP/MappingProfile.cs` | [T11](../phases/phase-3/T11.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/AccessDenied.cshtml` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/AccessDenied.cshtml.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Login/Index.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Login/Index.cshtml.cs` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Login/InputModel.cs` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Login/LoginOptions.cs` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Login/ViewModel.cs` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Logout/Index.cshtml` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Logout/Index.cshtml.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Logout/LoggedOut.cshtml` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Logout/LoggedOut.cshtml.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Logout/LoggedOutViewModel.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Account/Logout/LogoutOptions.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/All.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/All.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/Consent.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/Consent.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/ConsentOptions.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/Index.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/Index.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/InputModel.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/ViewModel.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Ciba/_ScopeListItem.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Consent/ConsentOptions.cs` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Consent/Index.cshtml` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Consent/Index.cshtml.cs` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Consent/InputModel.cs` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Consent/ViewModel.cs` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Consent/_ScopeListItem.cshtml` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/DeviceOptions.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/Index.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/Index.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/InputModel.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/Success.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/Success.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/ViewModel.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Device/_ScopeListItem.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Diagnostics/Index.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Diagnostics/Index.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Diagnostics/ViewModel.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Extensions.cs` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/ExternalLogin/Callback.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/ExternalLogin/Callback.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/ExternalLogin/Challenge.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/ExternalLogin/Challenge.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Grants/Index.cshtml` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Grants/Index.cshtml.cs` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Grants/ViewModel.cs` | [T19](../phases/phase-5/T19.en.md) |
| `src/TeduMicroservices.IDP/Pages/Home/Error/Index.cshtml` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Home/Error/Index.cshtml.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Home/Error/ViewModel.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Index.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Index.cshtml.cs` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Redirect/Index.cshtml` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/Redirect/Index.cshtml.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/SecurityHeadersAttribute.cs` | [T18](../phases/phase-5/T18.en.md) |
| `src/TeduMicroservices.IDP/Pages/ServerSideSessions/Index.cshtml` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/ServerSideSessions/Index.cshtml.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/Shared/_Layout.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Shared/_Nav.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/Shared/_ValidationSummary.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/TestUsers.cs` | [T23](../phases/phase-5/T23.en.md) |
| `src/TeduMicroservices.IDP/Pages/_ViewImports.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Pages/_ViewStart.cshtml` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/Persistence/IdentitySeed.cs` | [T14](../phases/phase-4/T14.en.md) |
| `src/TeduMicroservices.IDP/Persistence/Migrations/ConfigurationDb/20241105000821_Initial_ConfigurationDb.cs` | [T13](../phases/phase-4/T13.en.md) |
| `src/TeduMicroservices.IDP/Persistence/Migrations/ConfigurationDb/20241105000821_Initial_ConfigurationDb.Designer.cs` | [T13](../phases/phase-4/T13.en.md) |
| `src/TeduMicroservices.IDP/Persistence/Migrations/ConfigurationDb/ConfigurationDbContextModelSnapshot.cs` | [T13](../phases/phase-4/T13.en.md) |
| `src/TeduMicroservices.IDP/Persistence/Migrations/PersistedGrantDb/20241105000758_Initial_PersistedGrantDb.cs` | [T13](../phases/phase-4/T13.en.md) |
| `src/TeduMicroservices.IDP/Persistence/Migrations/PersistedGrantDb/20241105000758_Initial_PersistedGrantDb.Designer.cs` | [T13](../phases/phase-4/T13.en.md) |
| `src/TeduMicroservices.IDP/Persistence/Migrations/PersistedGrantDb/PersistedGrantDbContextModelSnapshot.cs` | [T13](../phases/phase-4/T13.en.md) |
| `src/TeduMicroservices.IDP/Persistence/SeedUserData.cs` | [T14](../phases/phase-4/T14.en.md) |
| `src/TeduMicroservices.IDP/Program.cs` | [T14](../phases/phase-4/T14.en.md) |
| `src/TeduMicroservices.IDP/Properties/launchSettings.json` | [T03](../phases/phase-1/T03.en.md) |
| `src/TeduMicroservices.IDP/Services/EmailService/IEmailSender.cs` | [T22](../phases/phase-5/T22.en.md) |
| `src/TeduMicroservices.IDP/Services/EmailService/SmtpMailService.cs` | [T22](../phases/phase-5/T22.en.md) |
| `src/TeduMicroservices.IDP/TeduMicroservices.IDP.csproj` | [T01](../phases/phase-1/T01.en.md) |
| `src/TeduMicroservices.IDP/tempkey.jwk` | [T26](../phases/phase-6/T26.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/css/site.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/css/site.min.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/css/site.scss` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/duende-logo.svg` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/favicon.ico` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/js/signin-redirect.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/js/signout-redirect.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-grid.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-grid.css.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-grid.min.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-grid.min.css.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.css.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.min.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.min.css.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap.css.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap.min.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/css/bootstrap.min.css.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.js.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.js.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.min.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/dist/js/bootstrap.min.js.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/LICENSE` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap/README.md` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/css/bootstrap-glyphicons.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/css/bootstrap-glyphicons.min.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/fonts/glyphicons/glyphicons-halflings-regular.eot` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/fonts/glyphicons/glyphicons-halflings-regular.svg` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/fonts/glyphicons/glyphicons-halflings-regular.ttf` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/fonts/glyphicons/glyphicons-halflings-regular.woff` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/fonts/glyphicons/glyphicons-halflings-regular.woff2` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/LICENSE` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/maps/glyphicons-fontawesome.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/maps/glyphicons-fontawesome.less` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/bootstrap4-glyphicons/maps/glyphicons-fontawesome.min.css` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/dist/jquery.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/dist/jquery.min.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/dist/jquery.min.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/dist/jquery.slim.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/dist/jquery.slim.min.js` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/dist/jquery.slim.min.map` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/LICENSE.txt` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP/wwwroot/lib/jquery/README.md` | [T17](../phases/phase-5/T17.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Common/ApiResult/ApiErrorResult.cs` | [T04](../phases/phase-2/T04.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Common/ApiResult/ApiResult.cs` | [T04](../phases/phase-2/T04.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Common/SystemConstants.cs` | [T04](../phases/phase-2/T04.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Domains/EntityBase.cs` | [T04](../phases/phase-2/T04.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Domains/IEntityBase.cs` | [T04](../phases/phase-2/T04.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Domains/IRepositoryBase.cs` | [T08](../phases/phase-3/T08.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Domains/IUnitOfWork.cs` | [T08](../phases/phase-3/T08.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Domains/RepositoryBase.cs` | [T08](../phases/phase-3/T08.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Domains/UnitOfWork.cs` | [T08](../phases/phase-3/T08.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Entities/Configuration/PermissionConfiguration.cs` | [T06](../phases/phase-2/T06.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Entities/Configuration/RoleConfiguration.cs` | [T06](../phases/phase-2/T06.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Entities/ModelBuilderExtensions.cs` | [T06](../phases/phase-2/T06.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Entities/Permission.cs` | [T05](../phases/phase-2/T05.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Entities/User.cs` | [T05](../phases/phase-2/T05.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Exceptions/EntityNotFoundException.cs` | [T04](../phases/phase-2/T04.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Persistence/Migrations/20241105001313_Init_Identity.cs` | [T07](../phases/phase-2/T07.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Persistence/Migrations/20241105001313_Init_Identity.Designer.cs` | [T07](../phases/phase-2/T07.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Persistence/Migrations/TeduIdentityContextModelSnapshot.cs` | [T07](../phases/phase-2/T07.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Persistence/TeduIdentityContext.cs` | [T06](../phases/phase-2/T06.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Repositories/IPermissionRepository.cs` | [T11](../phases/phase-3/T11.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Repositories/IRepositoryManager.cs` | [T11](../phases/phase-3/T11.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Repositories/PermissionRepository.cs` | [T11](../phases/phase-3/T11.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/Repositories/RepositoryManager.cs` | [T11](../phases/phase-3/T11.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/TeduMicroservices.IDP.Infrastructure.csproj` | [T01](../phases/phase-1/T01.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/ViewModels/PermissionAddModel.cs` | [T05](../phases/phase-2/T05.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/ViewModels/PermissionUserViewModel.cs` | [T05](../phases/phase-2/T05.en.md) |
| `src/TeduMicroservices.IDP.Infrastructure/ViewModels/PermissionViewModel.cs` | [T05](../phases/phase-2/T05.en.md) |
| `src/TeduMicroservices.IDP.Presentation/AssemblyReference.cs` | [T20](../phases/phase-5/T20.en.md) |
| `src/TeduMicroservices.IDP.Presentation/Controllers/AccountController.cs` | [T16](../phases/phase-4/T16.en.md) |
| `src/TeduMicroservices.IDP.Presentation/Controllers/PermissionsController.cs` | [T21](../phases/phase-5/T21.en.md) |
| `src/TeduMicroservices.IDP.Presentation/Program.cs` | [T24](../phases/phase-6/T24.en.md) |
| `src/TeduMicroservices.IDP.Presentation/Properties/launchSettings.json` | [T01](../phases/phase-1/T01.en.md) |
| `src/TeduMicroservices.IDP.Presentation/TeduMicroservices.IDP.Presentation.csproj` | [T01](../phases/phase-1/T01.en.md) |
| `TeduMicroservices.IDP.sln` | [T01](../phases/phase-1/T01.en.md) |

## External integration references (workspace-relative)

- `EcommerceMicroservices/src/BuildingBlocks/Infrastructure/Identity/TokenService.cs` — T27
- `EcommerceMicroservices/src/ApiGateways/OcelotApiGw/Controllers/TokenController.cs` — T27
- `EcommerceMicroservices/src/ApiGateways/OcelotApiGw/Extensions/ServiceExtensions.cs` — T27
- `EcommerceMicroservices/src/Services/Product.API/Extensions/ServiceExtensions.cs` — T27
- `EcommerceMicroservices/src/BuildingBlocks/Infrastructure/Identity/Authorization/ClaimRequirementFilter.cs` — T27
- `EcommerceMicroservices/src/WebApps/WebHealthStatus/appsettings.json` — T27

The commerce solution was inspected for IDP integration contracts; unrelated internals are outside this rebuild. Existing IDP target files are scaffolding, not accepted task evidence.
