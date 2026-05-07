using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models.usermodels
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }


        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }

        // Navigation property
        public virtual ICollection<Order> Orders { get; set; }

        public virtual ICollection<UserPhoto> Photos { get; set; } = new List<UserPhoto>();

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpirationDate { get; set; }



    }
}
