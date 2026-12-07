using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityModel;
using Duende.IdentityServer.Models;
using EcommerceMicroservices.IDP.Extensions;
using EcommerceMicroservices.IDP.Infrastructure.Common;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.Repositories.Interfaces;
using EcommerceMicroservices.IDP.Infrastructure.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace EcommerceMicroservices.IDP.Tests;

public sealed class IdentityProfileServiceTests
{
    internal static Mock<UserManager<User>> UserManagerMock() => new(
        Mock.Of<IUserStore<User>>(), Options.Create(new IdentityOptions()),
        new PasswordHasher<User>(), Array.Empty<IUserValidator<User>>(),
        Array.Empty<IPasswordValidator<User>>(), new UpperInvariantLookupNormalizer(),
        new IdentityErrorDescriber(), Mock.Of<IServiceProvider>(), Mock.Of<ILogger<UserManager<User>>>());

    private sealed class Fixture
    {
        public readonly User User = new() { Id = "subject-1", UserName = "profile@example.test",
            Email = "profile@example.test", FirstName = "Test", LastName = "User", Address = "Test address" };
        public readonly Mock<UserManager<User>> Users = UserManagerMock();
        public readonly Mock<IUserClaimsPrincipalFactory<User>> Claims = new();
        public readonly Mock<IPermissionRepository> Permissions = new();
        public readonly Mock<IRepositoryManager> Repositories = new();
        public readonly ClaimsPrincipal Subject = new(new ClaimsIdentity(new[] { new Claim(JwtClaimTypes.Subject, "subject-1") }));
        public IdentityProfileService Service => new(Claims.Object, Users.Object, Repositories.Object);
        public ProfileDataRequestContext Request => new(Subject, new Client(), "test", new[] { "permissions", "roles" });
        public Fixture()
        {
            Users.Setup(u => u.FindByIdAsync(User.Id)).ReturnsAsync(User);
            Users.Setup(u => u.GetRolesAsync(User)).ReturnsAsync(new List<string> { "role-id-1", "role-id-2" });
            Claims.Setup(c => c.CreateAsync(User)).ReturnsAsync(new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim("factory-claim", "preserved") })));
            Repositories.SetupGet(r => r.Permission).Returns(Permissions.Object);
            Permissions.Setup(p => p.GetPermissionsByUser(User)).ReturnsAsync(new[] {
                new PermissionUserViewModel("PRODUCT", "VIEW"), new PermissionUserViewModel("ROLE", "UPDATE") });
        }
    }

    [Fact]
    public async Task Profile_combines_factory_claims_identity_fields_role_ids_and_json_permissions()
    {
        var f = new Fixture(); var request = f.Request;
        await f.Service.GetProfileDataAsync(request, TestContext.Current.CancellationToken);
        Assert.Contains(request.IssuedClaims, c => c.Type == "factory-claim" && c.Value == "preserved");
        Assert.Contains(request.IssuedClaims, c => c.Type == SystemConstants.Claims.UserId && c.Value == f.User.Id);
        Assert.Contains(request.IssuedClaims, c => c.Type == ClaimTypes.Email && c.Value == f.User.Email);
        Assert.Contains(request.IssuedClaims, c => c.Type == ClaimTypes.NameIdentifier && c.Value == f.User.Id);
        Assert.Equal("role-id-1;role-id-2", Assert.Single(request.IssuedClaims, c => c.Type == "roles").Value);
        Assert.Equal(new[] { "PRODUCT.VIEW", "ROLE.UPDATE" }, JsonSerializer.Deserialize<string[]>(
            Assert.Single(request.IssuedClaims, c => c.Type == "permissions").Value));
        f.Permissions.Verify(p => p.GetPermissionsByUser(f.User), Times.Once);
    }

    [Fact]
    public async Task Profile_supports_empty_roles_and_permissions()
    {
        var f = new Fixture(); var request = f.Request;
        f.Users.Setup(u => u.GetRolesAsync(f.User)).ReturnsAsync(new List<string>());
        f.Permissions.Setup(p => p.GetPermissionsByUser(f.User)).ReturnsAsync(Array.Empty<PermissionUserViewModel>());
        await f.Service.GetProfileDataAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal("", Assert.Single(request.IssuedClaims, c => c.Type == "roles").Value);
        Assert.Equal("[]", Assert.Single(request.IssuedClaims, c => c.Type == "permissions").Value);
    }

    [Fact]
    public async Task Missing_user_fails_before_claim_factory_or_repository_access()
    {
        var f = new Fixture();
        f.Users.Setup(u => u.FindByIdAsync(f.User.Id)).ReturnsAsync((User?)null);
        await Assert.ThrowsAsync<ArgumentNullException>(() => f.Service.GetProfileDataAsync(f.Request, TestContext.Current.CancellationToken));
        f.Claims.Verify(c => c.CreateAsync(It.IsAny<User>()), Times.Never);
        f.Permissions.Verify(p => p.GetPermissionsByUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Repository_failure_propagates_without_issuing_partial_claims()
    {
        var f = new Fixture(); var request = f.Request;
        var failure = new InvalidOperationException("database unavailable");
        f.Permissions.Setup(p => p.GetPermissionsByUser(f.User)).ThrowsAsync(failure);
        Assert.Same(failure, await Assert.ThrowsAsync<InvalidOperationException>(() =>
            f.Service.GetProfileDataAsync(request, TestContext.Current.CancellationToken)));
        Assert.Empty(request.IssuedClaims);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Active_status_reflects_user_existence(bool exists)
    {
        var f = new Fixture();
        f.Users.Setup(u => u.FindByIdAsync(f.User.Id)).ReturnsAsync(exists ? f.User : null);
        var request = new IsActiveContext(f.Subject, new Client(), "test");
        await f.Service.IsActiveAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(exists, request.IsActive);
        f.Permissions.VerifyNoOtherCalls();
    }
}
