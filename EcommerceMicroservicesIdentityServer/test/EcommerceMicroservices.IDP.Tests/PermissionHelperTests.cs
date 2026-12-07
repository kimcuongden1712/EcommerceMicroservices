using EcommerceMicroservices.IDP.Common;

namespace EcommerceMicroservices.IDP.Tests;

public sealed class PermissionHelperTests
{
    [Theory]
    [InlineData("PRODUCT", "VIEW", "PRODUCT.VIEW")]
    [InlineData("ROLE", "DELETE", "ROLE.DELETE")]
    [InlineData("", "VIEW", ".VIEW")]
    [InlineData("ROLE", "", "ROLE.")]
    [InlineData(null, null, ".")]
    public void Permission_code_preserves_the_current_join_contract(string? function, string? command, string expected)
        => Assert.Equal(expected, PermissionHelper.GetPermission(function!, command!));

    [Fact]
    public void Catalog_contains_each_supported_function_command_once()
    {
        var expected = new[] { "ROLE.VIEW", "ROLE.CREATE", "ROLE.UPDATE", "ROLE.DELETE",
            "PRODUCT.VIEW", "PRODUCT.CREATE", "PRODUCT.UPDATE", "PRODUCT.DELETE" };
        var actual = PermissionHelper.GetAllPermissions()
            .Select(p => PermissionHelper.GetPermission(p.Function, p.Command)).ToArray();
        Assert.Equal(expected.Order(), actual.Order());
        Assert.Equal(actual.Length, actual.Distinct().Count());
    }

    [Fact]
    public void Mutating_a_catalog_does_not_modify_subsequent_calls()
    {
        var first = PermissionHelper.GetAllPermissions();
        first.Clear();
        Assert.Equal(8, PermissionHelper.GetAllPermissions().Count);
    }
}
