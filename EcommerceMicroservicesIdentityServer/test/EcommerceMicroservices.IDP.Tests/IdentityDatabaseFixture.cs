using EcommerceMicroservices.IDP.Extensions;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceMicroservices.IDP.Tests;

// A private relational database per test; no appsettings, secrets or SQL Server are read.
internal sealed class IdentityDatabaseFixture : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    public ServiceProvider Services { get; }

    public IdentityDatabaseFixture(Action<IdentityOptions>? configure = null)
    {
        _connection.Open();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped<EcommerceIdentityContext>(_ => new SqliteIdentityContext(
            new DbContextOptionsBuilder<EcommerceIdentityContext>().UseSqlite(_connection).Options));
        services.AddIdentityCore<User>(o =>
        {
            o.Password.RequireNonAlphanumeric = false;
            o.Password.RequireDigit = false;
            o.Password.RequireUppercase = false;
            o.Password.RequireLowercase = false;
            o.Password.RequiredLength = 6;
            o.User.RequireUniqueEmail = true;
            configure?.Invoke(o);
        }).AddRoles<IdentityRole>()
          .AddEntityFrameworkStores<EcommerceIdentityContext>()
          .AddUserStore<EcommerceUserStore>();
        Services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>().Database.EnsureCreated();
    }

    private sealed class SqliteIdentityContext(DbContextOptions<EcommerceIdentityContext> options)
        : EcommerceIdentityContext(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Production maps this generated int key as varchar(50). SQLite requires INTEGER
            // for AUTOINCREMENT; preserve all keys, indexes and relationships.
            builder.Entity<IdentityRoleClaim<string>>().Property(c => c.Id).HasColumnType("INTEGER");
        }
    }

    public void Dispose()
    {
        Services.Dispose();
        _connection.Dispose();
    }
}
