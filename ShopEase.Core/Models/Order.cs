using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopEase.Core.Models.usermodels;

namespace ShopEase.Core.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key to ApplicationUser
        [Required]
        public Guid UserId { get; set; }

        // Navigation property to ApplicationUser
        public virtual ApplicationUser User { get; set; }

        // Order Date
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // Total Price
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Navigation: An order can have many items
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
