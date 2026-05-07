using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } // Visa, MasterCard, COD, Wallet...

        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Success, Failed

        [MaxLength(100)]
        public string? TransactionId { get; set; } // راجع من بوابة الدفع

        public DateTime? PaidAt { get; set; } 

        // Navigation Property
        public virtual Order Order { get; set; }
    }
}
