using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityModel;
using Duende.IdentityServer;

namespace EcommerceMicroservices.IDP.Tests;

// Template fixtures only: ConfigureIdentityServer does not register AddTestUsers.
public sealed class TestUsersTests
{
    [Fact]
    public void Template_users_have_distinct_valid_subjects_and_typed_claims()
    {
        var users = TestUsers.Users;
        Assert.Equal(new[] { "alice", "bob" }, users.Select(u => u.Username));
        Assert.Equal(users.Count, users.Select(u => u.SubjectId).Distinct().Count());
        Assert.All(users, user =>
        {
            Assert.True(Guid.TryParse(user.SubjectId, out _));
            var emailVerified = Assert.Single(user.Claims, c => c.Type == JwtClaimTypes.EmailVerified);
            Assert.Equal("true", emailVerified.Value);
            Assert.Equal(ClaimValueTypes.Boolean, emailVerified.ValueType);
            var address = Assert.Single(user.Claims, c => c.Type == JwtClaimTypes.Address);
            Assert.Equal(IdentityServerConstants.ClaimValueTypes.Json, address.ValueType);
            using var json = JsonDocument.Parse(address.Value);
            Assert.Equal("Germany", json.RootElement.GetProperty("country").GetString());
            Assert.Single(user.Claims, c => c.Type == JwtClaimTypes.Email);
        });
    }

    [Fact]
    public void Template_data_is_isolated_between_calls()
    {
        var users = TestUsers.Users;
        users[0].Claims.Clear();
        users.Clear();
        Assert.Equal(2, TestUsers.Users.Count);
        Assert.NotEmpty(TestUsers.Users[0].Claims);
    }
}
