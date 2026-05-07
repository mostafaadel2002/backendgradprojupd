using ShopEase.Core.Models.usermodels;
using ShopEase.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class orderreturnDTO
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public DateTime OrderDate { get; set; } 

        public decimal TotalAmount { get; set; }

        public virtual ICollection<OrderItemDTO> OrderItems { get; set; } 
    }
}
