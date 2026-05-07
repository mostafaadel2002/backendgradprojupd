using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{ 

    
        public class Product
        {
            [Key]
            public int Id { get; set; }

            [Required, MaxLength(200)]
            public string Name { get; set; }

            [Required, MaxLength(200)]
            public string Description { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal Price { get; set; }

        

        // Foreign Key
             [Required]
            public int CategoryId { get; set; }
            public virtual Category Category { get; set; }

            // Navigation
            public virtual ICollection<OrderItem> OrderItems { get; set; }

        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
    }



