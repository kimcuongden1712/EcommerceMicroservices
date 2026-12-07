using EcommerceMicroservices.IDP.Infrastructure.Domains;

namespace EcommerceMicroservices.IDP.Infrastructure.ViewModels;

public class PermissionViewModel : EntityBase<long>
{
    public string RoleId
    {
        get; set;
    }

    public string Function
    {
        get; set;
    }

    public string Command
    {
        get; set;
    }
}