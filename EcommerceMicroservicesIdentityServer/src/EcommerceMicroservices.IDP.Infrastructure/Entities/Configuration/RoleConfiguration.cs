using EcommerceMicroservices.IDP.Infrastructure.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommerceMicroservices.IDP.Infrastructure.Entities.Configuration;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure (EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Name = SystemConstants.Roles.Administrator,
                NormalizedName = SystemConstants.Roles.Administrator.ToUpper(),
                Id = "b6105f01-18f5-433c-91e0-dbd80d27e7f4",
                ConcurrencyStamp = "8d247eb4-fea3-45ab-a6d1-57a5b3f737fa"
            },
            new IdentityRole
            {
                Name = SystemConstants.Roles.Customer,
                NormalizedName = SystemConstants.Roles.Customer.ToUpper(),
                Id = "b4365573-ff95-4015-8dd0-adf0650354a2",
                ConcurrencyStamp = "7d0335da-f962-4f90-b290-332479fe5f6f"
            }
        );
    }
}