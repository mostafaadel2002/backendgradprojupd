using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{
    public class CategoryPhoto
    {
        public int Id { get; set; }
        public string Url { get; set; }               // Cloudinary URL
        public string PublicId { get; set; }          // Cloudinary public ID
        public bool IsMain { get; set; }              // Main photo ==> true/false

        // Foreign key
        public int CategoryId { get; set; }
        public virtual Category category { get; set; }
    }
}
