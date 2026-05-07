using ShopEase.Core.Models.usermodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models
{
    public class Review
    {

        public int Id { get; set; }
        public Guid UserId { get; set; }
        public virtual ApplicationUser User { get; set; }


        public string UserName { get; set; }

        public string? Image { get; set; }

        public int? ProductId { get; set; }  
        public virtual Product? Product { get; set; }

        public bool? IsProjectReview { get; set; } 
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
