using AutoMapper;
using EcommerceMicroservices.IDP.Infrastructure.Entities;
using EcommerceMicroservices.IDP.Infrastructure.ViewModels;

namespace EcommerceMicroservices.IDP;

public class MappingProfile : Profile
{
    public MappingProfile ()
    {
        CreateMap<Permission, PermissionViewModel>();
        CreateMap<Permission, PermissionUserViewModel>();
    }
}