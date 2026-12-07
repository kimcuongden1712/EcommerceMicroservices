using EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.ViewModels;

namespace EcommerceMicroservices.IDP.Infrastructure.Repositories.Interfaces;

public interface IPermissionRepository : IRepositoryBase<Permission, long>
{
    Task<IReadOnlyList<PermissionViewModel>> GetPermissionsByRole (string roleId);
    Task<PermissionViewModel?> CreatePermission (string roleId, PermissionAddModel model);
    Task DeletePermission (string roleId, string function, string command);
    Task UpdatePermissionsByRoleId (string roleId, IEnumerable<PermissionAddModel> permissionCollection);
    Task<IEnumerable<PermissionUserViewModel>> GetPermissionsByUser (User user);
}