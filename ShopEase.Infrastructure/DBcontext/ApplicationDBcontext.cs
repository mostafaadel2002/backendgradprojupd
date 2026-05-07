using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopEase.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ShopEase.Core.Models.usermodels;
using ShopEase.Core.SeedConfiguration;


namespace ShopEase.Infrastructure.DBcontext
{
    public class ApplicationDBcontext : IdentityDbContext<ApplicationUser, ApplicationRole,Guid>
    {
        public ApplicationDBcontext(DbContextOptions options) : base(options)
        {
        }

        
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<UserPhoto> UserPhotos { get; set; }

        public DbSet<CategoryPhoto> CategoryPhotos { get; set; }

        
        
        public DbSet<Payment> Payments { get; set; }

        public DbSet<Review> Reviews { get; set; }





        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
           
            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new UserRoleConfiguration());
        }

    }
}
