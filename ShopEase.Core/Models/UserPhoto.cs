using ShopEase.Core.Models.usermodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{
    public class UserPhoto
    {
        public int Id { get; set; }
        public string Url { get; set; }               // Cloudinary URL
        public string PublicId { get; set; }          // Cloudinary public ID
        public bool IsMain { get; set; }              // Profile photo

        // Foreign key
        public Guid UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
