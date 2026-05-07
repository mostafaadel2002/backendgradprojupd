using ShopEase.Core.Models.usermodels;
using ShopEase.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class AddreviewDTO
    {
        public string UserName { get; set; }
        public int? ProductId { get; set; }   
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
