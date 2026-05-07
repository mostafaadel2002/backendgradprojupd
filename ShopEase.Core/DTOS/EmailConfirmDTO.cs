using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class EmailConfirmDTO
    {
        public string Email { get; set; }
        public string Token { get; set; }
    }
}
