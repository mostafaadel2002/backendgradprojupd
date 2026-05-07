using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopEase.Core.DTOS;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models.usermodels;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static ShopEase.Infrastructure.Repository.JWT;

namespace ShopEase.Infrastructure.Repository
{
    public class JWT : IJWT
    {
        
            private readonly IConfiguration _configuration;
            public JWT(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public AuthResponce GenerateToken(ApplicationUser user, IList<string> roles)
            {
                DateTime expiration = DateTime.UtcNow.AddMinutes
             (Convert.ToDouble(_configuration["Jwt:EXPIRATION_MINUTES"]));

            var claims = new List<Claim>
{
    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    // iat MUST be numeric:
    new Claim(
        JwtRegisteredClaimNames.Iat,
        DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
        ClaimValueTypes.Integer64
    ),

    // Use NameIdentifier ONCE for the user id
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
};

            // roles
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            ;


            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(
             Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
             );
                SigningCredentials signingCredentials = new SigningCredentials
                            (securityKey, SecurityAlgorithms.HmacSha256);

                JwtSecurityToken Token = new JwtSecurityToken
                 (
                   _configuration["Jwt:Issuer"],
                   _configuration["Jwt:Audience"],
                   claims,
                   expires: expiration,
                   signingCredentials: signingCredentials
                 );

                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                string token = handler.WriteToken(Token);

                return new AuthResponce()
                {
                    Token = token,
                    Expiration = expiration,
                    Personname = user.UserName,
                    Email = user.Email,
                    RefreshToken = GenerateRefreshToken(),
                    RefreshTokenExpirationDate = DateTime.Now.AddDays(Convert.ToInt32(_configuration["RefreshToken:EXPIRATION_MINUTES"]))


                };

            }
            private string GenerateRefreshToken()
            {
                byte[] bytes = new byte[64];
                var randomNumberGenerator = RandomNumberGenerator.Create();
                randomNumberGenerator.GetBytes(bytes);
                return Convert.ToBase64String(bytes);
            }

            public ClaimsPrincipal? GetPrincipalFromJwtToken(string? token)
            {
                var tokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])),

                    ValidateLifetime = false //should be false
                };

                JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();

                ClaimsPrincipal principal = jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                return principal;
            }

        }
    }

