using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEase.Core.Models.usermodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.SeedConfiguration
{
    public class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.HasData(
            new ApplicationRole
            {
                Id = Guid.Parse("82f8cb9f-cf67-46fc-b614-f61e233ac570"),
                Name = "Admin",
                NormalizedName = "ADMIN",
                Description = "Full access to manage the system"
            },
            new ApplicationRole
            {
                Id = Guid.Parse("96bd8623-a791-4776-9166-47c528b2ebc3"),
                Name = "User",
                NormalizedName = "USER",
                Description = "Can use the application with limited permissions"
            }
        );
        }
    }
}
