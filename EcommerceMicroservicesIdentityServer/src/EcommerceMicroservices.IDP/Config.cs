using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace EcommerceMicroservices.IDP;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
            new IdentityResource()
            {
                Name = "roles",
                DisplayName = "User role(s)",
                UserClaims = new List<string> { "roles" }
            }
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new("ecommerce_microservices_api.read", "Ecommerce Microservices API Read Scope"),
            new("ecommerce_microservices_api.write", "Ecommerce Microservices API Write Scope"),
            new("ecommerce_microservices_api.delete", "Ecommerce Microservices API Delete Scope"),
        };

    public static IEnumerable<ApiResource> ApiResources =>
        new ApiResource[]
        {
            new ApiResource("ecommerce_microservices_api_full", "Ecommerce Microservices API")
            {
                Scopes = new List<string> 
                { 
                    "ecommerce_microservices_api.read", 
                    "ecommerce_microservices_api.write", 
                    "ecommerce_microservices_api.delete" 
                },
                UserClaims = new List<string> 
                { 
                    "sub",
                    "name",
                    "email",
                    "roles",
                    "permissions"
                }
            },
            new ApiResource("ecommerce_microservices_api_read", "Ecommerce Microservices API")
            {
                Scopes = new List<string> { "ecommerce_microservices_api.read" }
            }
        };

    public static IEnumerable<Client> Clients =>
                new Client[]
        {
            new()
            {
                ClientName = "Ecommerce Microservices Swagger Client",
                ClientId = "ecommerce_microservices_swagger",

                AllowedGrantTypes = GrantTypes.Implicit,
                AllowAccessTokensViaBrowser = true,
                RequireConsent = false,
                AccessTokenLifetime = 60 * 60 * 2, // 2 hours

                RedirectUris = new List<string>()
                {
                    "https://localhost:5001/swagger/oauth2-redirect.html",
                    "http://localhost:5002/swagger/oauth2-redirect.html",
                    "http://localhost:5020/swagger/oauth2-redirect.html",
                    "http://localhost:6001/swagger/oauth2-redirect.html",
                    "http://localhost:6002/swagger/oauth2-redirect.html",
                    "http://localhost:6020/swagger/oauth2-redirect.html",
                },
                PostLogoutRedirectUris = new List<string>()
                {

                    "https://localhost:5001/swagger/oauth2-redirect.html",
                    "http://localhost:5002/swagger/oauth2-redirect.html",
                    "http://localhost:5020/swagger/oauth2-redirect.html",
                    "http://localhost:6001/swagger/oauth2-redirect.html",
                    "http://localhost:6002/swagger/oauth2-redirect.html",
                    "http://localhost:6020/swagger/oauth2-redirect.html",
                },
                AllowedCorsOrigins = new List<string>()
                {
                    "https://localhost:5001",
                    "http://localhost:5002",
                    "http://localhost:5020",
                    "http://localhost:6001",
                    "http://localhost:6002",
                    "http://localhost:6020",
                },
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    "ecommerce_microservices_api.read",
                    "ecommerce_microservices_api.write",
                    "ecommerce_microservices_api.delete"
                }
            },
            new()
            {
                ClientName = "Ecommerce Microservices Postman Client",
                ClientId = "ecommerce_microservices_postman",
                Enabled = true,
                ClientUri = null,
                RequireClientSecret = true,
                ClientSecrets = new[]
                {
                    new Secret("SuperStrongSecret".Sha512())
                },
                AllowedGrantTypes = new[]
                {
                    GrantType.ClientCredentials,
                    GrantType.ResourceOwnerPassword
                },
                RequireConsent = false,
                AccessTokenLifetime = 60 * 60 * 2,
                AllowOfflineAccess = true,
                RedirectUris = new List<string>
                {
                    "https://www.getpostman.com/oauth2/callback"
                },
                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    "roles",
                    "ecommerce_microservices_api.read",
                    "ecommerce_microservices_api.write",
                    "ecommerce_microservices_api.delete",
                }
            },
        };
}
