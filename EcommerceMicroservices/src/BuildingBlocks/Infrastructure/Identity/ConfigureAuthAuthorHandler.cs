using Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Shared.Configurations;

namespace Infrastructure.Identity;

public static class ConfigureAuthAuthorHandler
{
    public static void ConfigureAuthenticationHandler (this IServiceCollection services, IHostEnvironment environment)
    {
        var configuration = services.GetOptions<ApiConfiguration>("ApiConfiguration");
        if (configuration == null || string.IsNullOrEmpty(configuration.IssuerUri) ||
            string.IsNullOrEmpty(configuration.ApiName))
            throw new Exception("ApiConfiguration is not configured!");

        var issuerUri = configuration.IssuerUri;
        var apiName = configuration.ApiName;
        var authScheme = JwtBearerDefaults.AuthenticationScheme;
        var builderEnvironmentIsDevelopment = environment.IsDevelopment() || environment.IsEnvironment("Local");
        services.AddAuthentication(authScheme)
            .AddJwtBearer(authScheme, opt =>
            {
                opt.Authority = issuerUri;
                opt.Audience = apiName;
                opt.RequireHttpsMetadata = !builderEnvironmentIsDevelopment;
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidAudience = configuration.ApiName
                };
            });
    }

    public static void ConfigureAuthorization (this IServiceCollection services)
    {
        const string readScope = "ecommerce_microservices_api.read";
        const string writeScope = "ecommerce_microservices_api.write";
        const string deleteScope = "ecommerce_microservices_api.delete";
        var scheme = JwtBearerDefaults.AuthenticationScheme;

        services.AddAuthorization(
            options =>
            {
                var scopePolicies = new Dictionary<string, string>
                {
                    ["ApiRead"] = "ecommerce_microservices_api.read",
                    ["ApiWrite"] = "ecommerce_microservices_api.write",
                    ["ApiDelete"] = "ecommerce_microservices_api.delete"
                };

                foreach (var entry in scopePolicies) {
                    var requiredScope = entry.Value;
                    options.AddPolicy(entry.Key, policy =>
                    {
                        policy.AddAuthenticationSchemes(scheme);
                        policy.RequireAuthenticatedUser();
                        policy.RequireAssertion(context =>
                        context.User.FindAll("scope")
                            .SelectMany(claim => claim.Value.Split(
                                ' ',
                                StringSplitOptions.RemoveEmptyEntries))
                            .Contains(requiredScope, StringComparer.Ordinal));
                    });
                }
            });
    }
}