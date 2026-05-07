using ShopEase.Core.Models.usermodels;
using ShopEase.Core.DTOS;
using System.Security.Claims;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.IRepository
{
    public interface IJWT
    {

        public AuthResponce GenerateToken(ApplicationUser user,IList<string> roles);

        public ClaimsPrincipal? GetPrincipalFromJwtToken(string? token);
    }
}
