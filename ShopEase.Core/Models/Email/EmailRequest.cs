using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.Models.Email
{
    public class EmailRequest
    {
       
        public string To { get; set; } = "";                 // single recipient (extend to list if needed)
        public string Subject { get; set; } = "";
        public string HtmlBody { get; set; } = "";
        // Accept attachments via multipart/form-data
        public List<IFormFile>? Attachments { get; set; }
    }
}
