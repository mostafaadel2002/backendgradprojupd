using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class AddtocartDTO
    {
        public virtual ICollection<CartitemDTO> Cartitems { get; set; } = new List<CartitemDTO>();


    }
}
