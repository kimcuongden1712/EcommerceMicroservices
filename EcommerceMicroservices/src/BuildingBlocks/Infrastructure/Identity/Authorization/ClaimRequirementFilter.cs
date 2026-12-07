using System.Text.Json;
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Shared.Common.Constants;

namespace Infrastructure.Identity.Authorization;

public class ClaimRequirementFilter : IAuthorizationFilter
{
    private readonly CommandCode _commandCode;
    private readonly FunctionCode _functionCode;

    public ClaimRequirementFilter(FunctionCode functionCode, CommandCode commandCode)
    {
        _functionCode = functionCode;
        _commandCode = commandCode;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var requiredPermission = PermissionHelper.GetPermission(_functionCode, _commandCode);
        var permissionsClaim = context.HttpContext.User.FindAll(SystemConstants.Claims.Permissions);
        foreach (var claim in permissionsClaim)
        {
            if (string.Equals(claim.Value, requiredPermission, StringComparison.Ordinal))
                return;

            try
            {
                var permissions =
                    JsonSerializer.Deserialize<List<string>>(claim.Value);

                if (permissions?.Any(permission => string.Equals(permission,requiredPermission,StringComparison.Ordinal)) == true)
                    return;
                
            }
            catch (JsonException)
            {
            }
        }        
        context.Result = new ForbidResult();
    }
}