using EcommerceMicroservices.IDP.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EcommerceMicroservices.IDP.Infrastructure.Persistence;

public class EcommerceIdentityContext : IdentityDbContext<User>
{
    public IDbConnection Connection => Database.GetDbConnection();
    public EcommerceIdentityContext (DbContextOptions<EcommerceIdentityContext> options) : base(options)
    {
    }

    public DbSet<Permission> Permissions
    {
        get; set;
    }

    protected override void OnModelCreating (ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(EcommerceIdentityContext).Assembly);
        builder.ApplyIdentityConfiguration();
    }
}