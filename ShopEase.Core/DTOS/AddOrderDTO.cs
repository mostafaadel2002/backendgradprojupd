using ShopEase.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class AddOrderDTO
    {
       
        
        [Required]
        public ICollection<OrderItemDTO> OrderItems { get; set; } 
    }
}
