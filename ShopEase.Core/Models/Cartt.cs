using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{
    public class Cartt
    {
        public required string Id { get; set; }

        public virtual ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
    }
}
