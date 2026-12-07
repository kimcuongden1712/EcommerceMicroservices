using System.Security.Claims;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace EcommerceMicroservices.IDP.Tests;

public sealed class SeedUserDataTests
{
    [Theory]
    [InlineData("create")]
    [InlineData("role")]
    [InlineData("claims")]
    public async Task Identity_failure_is_reported_and_later_seed_steps_are_not_run(string stage)
    {
        var users = IdentityProfileServiceTests.UserManagerMock();
        var failure = IdentityResult.Failed(new IdentityError { Code = "TestFailure", Description = "injected " + stage });
        users.Setup(u => u.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        users.Setup(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(stage == "create" ? failure : IdentityResult.Success);
        users.Setup(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(stage == "role" ? failure : IdentityResult.Success);
        users.Setup(u => u.AddClaimsAsync(It.IsAny<User>(), It.IsAny<IEnumerable<Claim>>())).ReturnsAsync(failure);
        var services = new ServiceCollection();
        services.AddScoped(_ => users.Object);
        using var provider = services.BuildServiceProvider();
        var error = await Assert.ThrowsAsync<Exception>(() => provider.EnsureSeedDataAsync());
        Assert.Equal("injected " + stage, error.Message);
        users.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>()), stage == "create" ? Times.Never() : Times.Once());
        users.Verify(u => u.AddClaimsAsync(It.IsAny<User>(), It.IsAny<IEnumerable<Claim>>()), stage == "claims" ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Missing_dependencies_are_reported()
    {
        using var provider = new ServiceCollection().BuildServiceProvider();
        await Assert.ThrowsAsync<InvalidOperationException>(() => provider.EnsureSeedDataAsync());
    }
}
