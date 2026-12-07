using System.Security.Claims;
using Duende.IdentityModel;
using EcommerceMicroservices.IDP.Common;
using EcommerceMicroservices.IDP.Infrastructure.Common;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using EcommerceMicroservices.IDP.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceMicroservices.IDP.Tests;

public sealed class SeedUserDataIntegrationTests
{
    [Fact]
    public async Task Repeated_seed_preserves_user_id_password_claims_and_permission_relationships()
    {
        using var f = new IdentityDatabaseFixture();
        await f.Services.EnsureSeedDataAsync();
        string id;
        string? passwordHash;
        using (var scope = f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
            var user = await db.Users.SingleAsync(TestContext.Current.CancellationToken);
            id = user.Id;
            passwordHash = user.PasswordHash;
            Assert.True(Guid.TryParse(id, out _));
            Assert.True(user.EmailConfirmed);
            var manager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            // Exercise the stored hash without copying the sample credential into test code.
            Assert.NotEmpty(user.PasswordHash!);
            Assert.Equal("Alice", user.FirstName);
            Assert.Equal("Smith", user.LastName);
            var role = await db.Roles.SingleAsync(r => r.Name == SystemConstants.Roles.Administrator,
                TestContext.Current.CancellationToken);
            var membership = await db.UserRoles.SingleAsync(TestContext.Current.CancellationToken);
            Assert.Equal(id, membership.UserId);
            Assert.Equal(role.Id, membership.RoleId);
            var claims = await manager.GetClaimsAsync(user);
            Assert.Equal(7, claims.Count);
            Assert.Contains(claims, c => c.Type == SystemConstants.Claims.UserName && c.Value == user.UserName);
            Assert.Contains(claims, c => c.Type == SystemConstants.Claims.FirstName && c.Value == user.FirstName);
            Assert.Contains(claims, c => c.Type == SystemConstants.Claims.LastName && c.Value == user.LastName);
            Assert.Contains(claims, c => c.Type == JwtClaimTypes.Address && c.Value == user.Address);
            Assert.Contains(claims, c => c.Type == ClaimTypes.NameIdentifier && c.Value == id);
            Assert.Contains(claims, c => c.Type == JwtClaimTypes.Email && c.Value == user.Email);
            Assert.Contains(claims, c => c.Type == SystemConstants.Claims.Roles && c.Value == role.Name);
            var permissions = await db.Permissions.ToListAsync(TestContext.Current.CancellationToken);
            Assert.Equal(8, permissions.Count);
            Assert.All(permissions, p => Assert.Equal(role.Id, p.RoleId));
            Assert.Equal(PermissionHelper.GetAllPermissions().Select(p => (p.Function, p.Command)).Order(),
                permissions.Select(p => (p.Function, p.Command)).Order());
        }
        await f.Services.EnsureSeedDataAsync();
        using var verification = f.Services.CreateScope();
        var context = verification.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
        Assert.Equal(id, (await context.Users.SingleAsync(TestContext.Current.CancellationToken)).Id);
        Assert.Equal(passwordHash, (await context.Users.SingleAsync(TestContext.Current.CancellationToken)).PasswordHash);
        Assert.Equal(2, await context.Roles.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(1, await context.UserRoles.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(7, await context.UserClaims.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(8, await context.Permissions.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Existing_user_profile_is_preserved_and_empty_permissions_are_seeded()
    {
        using var f = new IdentityDatabaseFixture();
        await f.Services.EnsureSeedDataAsync();
        using (var scope = f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
            var user = await db.Users.SingleAsync(TestContext.Current.CancellationToken);
            user.FirstName = "Locally edited";
            db.Permissions.RemoveRange(db.Permissions);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
        await f.Services.EnsureSeedDataAsync();
        using var check = f.Services.CreateScope();
        var context = check.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
        Assert.Equal("Locally edited", (await context.Users.SingleAsync(TestContext.Current.CancellationToken)).FirstName);
        Assert.Equal(8, await context.Permissions.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Password_policy_failure_is_reported_without_creating_user_or_permissions()
    {
        using var f = new IdentityDatabaseFixture(o => o.Password.RequiredLength = 100);
        var error = await Assert.ThrowsAsync<Exception>(() => f.Services.EnsureSeedDataAsync());
        Assert.Contains("100", error.Message);
        using var scope = f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
        Assert.Empty(db.Users);
        Assert.Empty(db.Permissions);
    }

    [Fact]
    public async Task Database_failure_is_not_swallowed()
    {
        using var f = new IdentityDatabaseFixture();
        using (var scope = f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
            await db.Database.EnsureDeletedAsync(TestContext.Current.CancellationToken);
        }
        await Assert.ThrowsAsync<SqliteException>(() => f.Services.EnsureSeedDataAsync());
    }

    [Fact]
    public async Task Duplicate_permission_tuple_is_rejected_by_relational_unique_index()
    {
        using var f = new IdentityDatabaseFixture();
        await f.Services.EnsureSeedDataAsync();
        using var scope = f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
        var permission = await db.Permissions.FirstAsync(TestContext.Current.CancellationToken);
        db.Permissions.Add(new Permission(permission.Function, permission.Command, permission.RoleId));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Other_roles_permissions_do_not_prevent_administrator_seeding()
    {
        using var f = new IdentityDatabaseFixture();
        using (var scope = f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
            var customer = await db.Roles.SingleAsync(r => r.Name == SystemConstants.Roles.Customer,
                TestContext.Current.CancellationToken);
            db.Permissions.Add(new Permission("PRODUCT", "VIEW", customer.Id));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
        await f.Services.EnsureSeedDataAsync();
        using var check = f.Services.CreateScope();
        var context = check.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
        var admin = await context.Roles.SingleAsync(r => r.Name == SystemConstants.Roles.Administrator,
            TestContext.Current.CancellationToken);
        Assert.Equal(8, await context.Permissions.CountAsync(p => p.RoleId == admin.Id, TestContext.Current.CancellationToken));
        Assert.Equal(9, await context.Permissions.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Permission_query_failure_after_user_creation_is_not_swallowed()
    {
        using var f = new IdentityDatabaseFixture();
        using (var scope = f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
            await db.Database.ExecuteSqlRawAsync("DROP TABLE Permissions", TestContext.Current.CancellationToken);
        }
        await Assert.ThrowsAsync<SqliteException>(() => f.Services.EnsureSeedDataAsync());
        using var check = f.Services.CreateScope();
        Assert.Single(check.ServiceProvider.GetRequiredService<EcommerceIdentityContext>().Users);
    }
}
