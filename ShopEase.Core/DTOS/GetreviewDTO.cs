using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class GetreviewDTO
    {
        public int Id { get; set; }

        public string Image { get; set; }
        public string UserName { get; set; }
        public bool? IsProjectReview { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
