using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        // Navigation
        public virtual ICollection<Product> Products { get; set; }

        public virtual ICollection<CategoryPhoto> Images { get; set; } = new List<CategoryPhoto>();

    }
}

