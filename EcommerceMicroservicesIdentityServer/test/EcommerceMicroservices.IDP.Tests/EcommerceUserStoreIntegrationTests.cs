using EcommerceMicroservices.IDP.Extensions;
using EcommerceMicroservices.IDP.Infrastructure.Common;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using EcommerceMicroservices.IDP.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceMicroservices.IDP.Tests;

public sealed class EcommerceUserStoreIntegrationTests
{
    [Fact]
    public async Task Role_lookup_returns_assigned_ids_and_excludes_other_users_roles()
    {
        using var f = new IdentityDatabaseFixture();
        await f.Services.EnsureSeedDataAsync();
        using var scope = f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var admin = await db.Users.SingleAsync(TestContext.Current.CancellationToken);
        var role = await db.Roles.SingleAsync(r => r.Name == SystemConstants.Roles.Administrator,
            TestContext.Current.CancellationToken);
        Assert.Equal(new[] { role.Id }, await manager.GetRolesAsync(admin));
        var other = new User { UserName = "other@example.test", Email = "other@example.test",
            FirstName = "Other", LastName = "User", Address = "Test" };
        Assert.True((await manager.CreateAsync(other)).Succeeded);
        Assert.Empty(await manager.GetRolesAsync(other));
        Assert.True((await manager.AddToRoleAsync(other, SystemConstants.Roles.Customer)).Succeeded);
        Assert.Equal(new[] { role.Id }, await manager.GetRolesAsync(admin));
    }

    [Fact]
    public async Task Role_lookup_honors_cancellation()
    {
        using var f = new IdentityDatabaseFixture();
        using var scope = f.Services.CreateScope();
        var store = new EcommerceUserStore(scope.ServiceProvider.GetRequiredService<EcommerceIdentityContext>());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => store.GetRolesAsync(new User(), cancellation.Token));
    }
}
