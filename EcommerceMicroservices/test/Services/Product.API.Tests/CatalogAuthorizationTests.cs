using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Product.API.Contracts.V1;
using Product.API.Controllers.V1;
using Product.API.Extensions;
using Product.API.Services.V1.Interfaces;
using Serilog;
using Shared.Configurations;

namespace Product.API.Tests;

public sealed class CatalogAuthorizationTests
{
    [Theory]
    [InlineData(false, null, "valid", 401, "PRODUCT.VIEW")]
    [InlineData(false, "", "valid", 403, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 200, "PRODUCT.VIEW")]
    [InlineData(false, "other ecommerce_microservices_api.read ecommerce_microservices_api.write", "valid", 200, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.write|ecommerce_microservices_api.read", "valid", 200, "PRODUCT.VIEW")]
    [InlineData(false, "ECOMMERCE_MICROSERVICES_API.READ", "valid", 403, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read.extra", "valid", 403, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.write", "valid", 403, "PRODUCT.VIEW")]
    [InlineData(true, "ecommerce_microservices_api.read", "valid", 403, "PRODUCT.CREATE")]
    [InlineData(true, "ecommerce_microservices_api.write", "valid", 201, "PRODUCT.CREATE")]
    [InlineData(true, "ecommerce_microservices_api.delete", "valid", 403, "PRODUCT.CREATE")]
    [InlineData(false, "ecommerce_microservices_api.read", "expired", 401, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read", "wrong-audience", 401, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read", "wrong-issuer", 401, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read", "wrong-key", 401, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read", "malformed", 401, "PRODUCT.VIEW")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, null)]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, "")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, "broken-json")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, "{}")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, "null")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, "product.view")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 403, "PRODUCT.CREATE")]
    [InlineData(false, "ecommerce_microservices_api.read", "valid", 200, "[\"OTHER\",\"PRODUCT.VIEW\"]")]
    [InlineData(true, "ecommerce_microservices_api.write", "valid", 201, "[\"PRODUCT.CREATE\"]")]
    public async Task Real_admin_endpoints_validate_bearer_tokens_scopes_and_problem_responses(
        bool write, string? scopes, string tokenKind, int expectedStatus, string? permission)
    {
        using var rsa = RSA.Create(2048);
        var key = new RsaSecurityKey(rsa) { KeyId = "product-test-key" };
        const string issuer = "https://identity.test";
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = "Testing", ApplicationName = typeof(ServiceExtensions).Assembly.FullName
        });
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DatabaseSettings:ConnectionString"] = "Server=localhost;Database=authorization_only",
            ["ApiConfiguration:ApiName"] = "product", ["ApiConfiguration:ApiVersion"] = "v1",
            ["ApiConfiguration:IssuerUri"] = issuer, ["ApiConfiguration:IdentityServerBaseUrl"] = issuer
        });
        builder.Services.AddSingleton(builder.Configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>()!);
        builder.Services.AddSingleton(builder.Configuration.GetSection("ApiConfiguration").Get<ApiConfiguration>()!);
        using var logger = new LoggerConfiguration().CreateLogger();
        builder.Services.AddSingleton<Serilog.ILogger>(logger);
        builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
        // Keep the real bearer handler and validators; provide local discovery/signing data.
        // No live Identity Server or application signing material is used.
        builder.Services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            var discovery = new OpenIdConnectConfiguration { Issuer = issuer };
            discovery.SigningKeys.Add(key);
            options.ConfigurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(discovery);
        });
        var service = new Mock<IAdminCatalogService>(MockBehavior.Strict);
        var category = new AdminCategoryResponse("1", null, "Test", "test", "Inactive", 0, 1);
        service.Setup(s => s.GetCategoriesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { category });
        service.Setup(s => s.CreateCategoryAsync(It.IsAny<CreateCategoryRequest>(), It.IsAny<CatalogAuditContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        builder.Services.AddSingleton(service.Object);
        await using var app = builder.Build();
        app.UseInfrastructure();
        await app.StartAsync(TestContext.Current.CancellationToken);
        using var client = app.GetTestClient();
        if (scopes is not null)
        {
            using var otherRsa = RSA.Create(2048);
            var signingKey = tokenKind == "wrong-key" ? new RsaSecurityKey(otherRsa) { KeyId = key.KeyId } : key;
            var now = DateTime.UtcNow;
            var claims = new List<Claim> { new("sub", "test-actor") };
            claims.AddRange(scopes.Split('|').Select(s => new Claim("scope", s)));
            if (permission is not null) claims.Add(new Claim("permissions", permission));
            var jwt = new JwtSecurityToken(
                tokenKind == "wrong-issuer" ? "https://other.test" : issuer,
                tokenKind == "wrong-audience" ? "other-api" : "product",
                claims,
                now.AddMinutes(-30), tokenKind == "expired" ? now.AddMinutes(-10) : now.AddMinutes(5),
                new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256));
            var token = tokenKind == "malformed" ? "broken.token" : new JwtSecurityTokenHandler().WriteToken(jwt);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        using var response = write
            ? await client.PostAsJsonAsync("/api/v1/admin/categories", new CreateCategoryRequest { Name = "Test", Slug = "test", SortOrder = 0 }, TestContext.Current.CancellationToken)
            : await client.GetAsync("/api/v1/admin/categories", TestContext.Current.CancellationToken);
        Assert.Equal(expectedStatus, (int)response.StatusCode);
        if (expectedStatus is 401 or 403)
        {
            service.VerifyNoOtherCalls();
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            Assert.Equal(expectedStatus, json.RootElement.GetProperty("status").GetInt32());
            Assert.Contains(expectedStatus == 401 ? "AUTHENTICATION_REQUIRED" : "FORBIDDEN", json.RootElement.ToString());
            Assert.Equal(expectedStatus == 401, response.Headers.WwwAuthenticate.Any(h => h.Scheme == "Bearer"));
        }
        else
        {
            if (write) service.Verify(s => s.CreateCategoryAsync(It.IsAny<CreateCategoryRequest>(), It.IsAny<CatalogAuditContext>(), It.IsAny<CancellationToken>()), Times.Once);
            else service.Verify(s => s.GetCategoriesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }

    [Fact]
    public void Every_admin_action_requires_the_scope_policy_matching_its_http_method()
    {
        var controllers = new[] { typeof(AdminCategoriesController), typeof(AdminProductsController), typeof(ProductImageAdminController) };
        var actions = 0;
        foreach (var controller in controllers)
        {
            Assert.NotEmpty(controller.GetCustomAttributes<AuthorizeAttribute>(true));
            foreach (var method in controller.GetMethods())
            {
                var verbs = method.GetCustomAttributes<HttpMethodAttribute>().SelectMany(a => a.HttpMethods).ToArray();
                if (verbs.Length == 0) continue;
                actions++;
                Assert.Empty(method.GetCustomAttributes<AllowAnonymousAttribute>(true));
                var policy = verbs.Contains("GET") ? "ApiRead" : "ApiWrite";
                Assert.Contains(method.GetCustomAttributes<AuthorizeAttribute>(true), a => a.Policy == policy);
                Assert.Single(method.GetCustomAttributes<Infrastructure.Identity.Authorization.ClaimRequirementAttribute>(true));
            }
        }
        Assert.Equal(17, actions);
    }
}
