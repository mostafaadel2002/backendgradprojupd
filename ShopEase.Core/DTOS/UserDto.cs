using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.DTOS
{
    public class UserDto
    {
        public string? Picture { get; set; }      
        public required string Name { get; set; }
        public required  string UserName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }

        public string? Address1 { get; set; }
        public string? Address2 { get; set; }     
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
    }
}
