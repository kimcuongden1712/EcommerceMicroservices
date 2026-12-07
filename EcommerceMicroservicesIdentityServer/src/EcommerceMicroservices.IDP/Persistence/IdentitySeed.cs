using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMicroservices.IDP.Persistence;

public static class IdentitySeed
{
    public static async Task<IHost> MigrateDatabaseAsync (this IHost host, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IdentitySqlConnection");
        using var scope = host.Services.CreateScope();

        await using var configurationDbContext = scope.ServiceProvider
            .GetRequiredService<ConfigurationDbContext>();
        configurationDbContext.Database.SetConnectionString(connectionString);
        await configurationDbContext.Database.MigrateAsync();

        await using var persistedGrantDbContext = scope.ServiceProvider
            .GetRequiredService<PersistedGrantDbContext>();
        persistedGrantDbContext.Database.SetConnectionString(connectionString);
        await persistedGrantDbContext.Database.MigrateAsync();

        await using var ecommerceIdentityContext = scope.ServiceProvider
           .GetRequiredService<EcommerceIdentityContext>();
        ecommerceIdentityContext.Database.SetConnectionString(connectionString);
        await ecommerceIdentityContext.Database.MigrateAsync();
        try {
            if (!configurationDbContext.Clients.Any()) {
                foreach (var client in Config.Clients) {
                    configurationDbContext.Clients.Add(client.ToEntity());
                }
            }

            if (!configurationDbContext.IdentityResources.Any()) {
                foreach (var resource in Config.IdentityResources) {
                    configurationDbContext.IdentityResources.Add(resource.ToEntity());
                }
            }

            if (!configurationDbContext.ApiScopes.Any()) {
                foreach (var apiScope in Config.ApiScopes) {
                    configurationDbContext.ApiScopes.Add(apiScope.ToEntity());
                }
            }

            if (!configurationDbContext.ApiResources.Any()) {
                foreach (var resource in Config.ApiResources) {
                    configurationDbContext.ApiResources.Add(resource.ToEntity());
                }
            }

            await configurationDbContext.SaveChangesAsync();
            await persistedGrantDbContext.SaveChangesAsync();
            await ecommerceIdentityContext.SaveChangesAsync();
        }
        catch (Exception e) {
            Console.WriteLine(e);
            throw;
        }

        return host;
    }
}