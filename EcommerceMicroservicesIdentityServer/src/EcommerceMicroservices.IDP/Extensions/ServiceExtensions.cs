using EcommerceMicroservices.IDP.Common;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi;
namespace EcommerceMicroservices.IDP.Extensions;

public static class ServiceExtensions
{
    internal static IServiceCollection AddConfigurationSettings (this IServiceCollection services,
        IConfiguration configuration)
    {
        var emailSettings = configuration.GetSection(nameof(SMTPEmailSetting))
            .Get<SMTPEmailSetting>();
        services.AddSingleton(emailSettings);

        return services;
    }
    public static void ConfigureCors (this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", builder => builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
        });
    }

    public static void ConfigureIdentityServer (this IServiceCollection services, IConfiguration configuration)
    {
        var issuerUri = configuration.GetSection("IdentityServer:IssuerUri").Value;
        services.AddIdentityServer(options =>
            {
                // https://docs.duendesoftware.com/identityserver/v6/fundamentals/resources/api_scopes#authorization-based-on-scopes
                options.EmitStaticAudienceClaim = true;
                options.Events.RaiseErrorEvents = true;
                options.Events.RaiseInformationEvents = true;
                options.Events.RaiseFailureEvents = true;
                options.Events.RaiseSuccessEvents = true;
                options.IssuerUri = issuerUri;
            })
            // not recommended for production - you need to store your key material somewhere secure
            .AddDeveloperSigningCredential()
            .AddInMemoryIdentityResources(Config.IdentityResources)
            .AddInMemoryApiResources(Config.ApiResources)
            .AddInMemoryApiScopes(Config.ApiScopes)
            .AddInMemoryClients(Config.Clients)
            //.AddTestUsers(TestUsers.Users)
            .UseIdentityServerStoreConfig(configuration)
            .AddAspNetIdentity<User>()
            .AddProfileService<IdentityProfileService>()
            ;
    }

    private static IIdentityServerBuilder UseIdentityServerStoreConfig (this IIdentityServerBuilder builder, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IdentitySqlConnection");
        builder
            .AddConfigurationStore(opt =>
            {
                opt.ConfigureDbContext = c => c.UseSqlServer(
                    connectionString,
                    buider => buider.MigrationsAssembly("EcommerceMicroservices.IDP"));
            })
            .AddOperationalStore(opt =>
            {
                opt.ConfigureDbContext = c => c.UseSqlServer(
                    connectionString,
                    buider => buider.MigrationsAssembly("EcommerceMicroservices.IDP"));
            });
        return builder;
    }

    public static void ConfigureIdentity (this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IdentitySqlConnection");
        services
            .AddDbContext<EcommerceIdentityContext>(options => options
                .UseSqlServer(connectionString))
            .AddIdentity<User, IdentityRole>(opt =>
            {
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequireDigit = false;
                opt.Password.RequiredLength = 6;
                opt.Password.RequireUppercase = false;
                opt.Password.RequireLowercase = false;
                opt.User.RequireUniqueEmail = true;
                opt.Lockout.AllowedForNewUsers = true;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                opt.Lockout.MaxFailedAccessAttempts = 3;
            })
            .AddEntityFrameworkStores<EcommerceIdentityContext>()
            .AddUserStore<EcommerceUserStore>()
            .AddDefaultTokenProviders();
    }

    public static void ConfigureSwagger (this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.EnableAnnotations();
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Ecommerce Identity Server API",
                Version = "v1",
                Contact = new OpenApiContact
                {
                    Name = "Ecommerce Identity Service"
                }
            });
            var identityServerBaseUrl = configuration.GetSection("IdentityServer:BaseUrl").Value;
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    Implicit = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"{identityServerBaseUrl}/connect/authorize"),
                        Scopes = new Dictionary<string, string>
                        {
                            { "ecommerce_microservices_api.read", "Ecommerce Microservices API Read Scope" },
                            { "ecommerce_microservices_api.write", "Ecommerce Microservices API Write Scope" },
                            { "ecommerce_microservices_api.delete", "Ecommerce Microservices API Delete Scope" }
                        }
                    }
                }
            });
            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>
                {
                    "ecommerce_microservices_api.read",
                    "ecommerce_microservices_api.write",
                    "ecommerce_microservices_api.delete"
                }
            });
        });
    }

    public static void ConfigureAuthentication (this IServiceCollection services)
    {
        services
            .AddAuthentication()
            .AddLocalApi("Bearer", option =>
            {
                option.ExpectedScope = "ecommerce_microservices_api.read";
            });
    }

    public static void ConfigureAuthorization (this IServiceCollection services)
    {
        services.AddAuthorization(
            options =>
            {
                options.AddPolicy("Bearer", policy =>
                {
                    policy.AddAuthenticationSchemes("Bearer");
                    policy.RequireAuthenticatedUser();
                });
            });
    }

    public static void ConfigureHealthChecks (this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IdentitySqlConnection");
        services.AddHealthChecks()
            .AddSqlServer(connectionString,
                name: "SqlServer Health",
                failureStatus: HealthStatus.Degraded);
    }
}