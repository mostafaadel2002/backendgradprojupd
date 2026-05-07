using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using ShopEase.Core.DTOS;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Core.Models.Email;
using ShopEase.Core.Models.usermodels;
using ShopEase.Infrastructure.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerceLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IJWT _jWT;
        private readonly IPhotoService _photoService;
        public readonly Irepository<ApplicationUser> UserRepository;
        private readonly IEmailSender _emailSender;


        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            IJWT jWT
,
            IPhotoService photoService,
            Irepository<ApplicationUser> userRepository,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _jWT = jWT;
            _photoService = photoService;
            UserRepository = userRepository;
            _emailSender = emailSender;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<ApplicationUser>> UserRegister(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resu = await FindUserByEmail(registerDTO.Email);
            if (resu != null)
            {
                return BadRequest(new { message = "Email already exists" });
            }

            ApplicationUser user = new ApplicationUser
                {
                    Email = registerDTO.Email,
                    UserName = registerDTO.UserName,
                    PhoneNumber = registerDTO.PhoneNumber,
                    Name=registerDTO.Name,
                    Address1 = registerDTO.Address1,
                    Address2 = registerDTO.Address2,
                    ZipCode = registerDTO.ZipCode,
                    State = registerDTO.State,
                    City = registerDTO.City,
                };
                var result = await _userManager.CreateAsync(user, registerDTO.Password);

                if (result.Succeeded)
                {
                   await _userManager.AddToRoleAsync(user, "User");
                var roles = await _userManager.GetRolesAsync(user);
                await _signInManager.SignInAsync(user, isPersistent: false);
                AuthResponce Auth = _jWT.GenerateToken(user, roles);
                user.RefreshToken = Auth.RefreshToken;
                user.RefreshTokenExpirationDate = Auth.RefreshTokenExpirationDate;
                await _userManager.UpdateAsync(user);
                return Ok(new AuthResponce
                {
                    Personname = user.UserName,
                    Email = user.Email,
                    Token = Auth.Token,
                    RefreshToken = Auth.RefreshToken,
                });
                
                }
            
            return BadRequest();

        }

        [HttpPost("Login")]
            public async Task<ActionResult<string>> UserLogin(LoginDTO loginDTO)
            {
            var ss = await _signInManager.PasswordSignInAsync(loginDTO.UserName, loginDTO.Password
             , isPersistent: false, lockoutOnFailure: false);
            if (ss.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(loginDTO.UserName);
                if (user == null)
                {
                    return NotFound("Email not Found");
                }
                var roles = await _userManager.GetRolesAsync(user);
              AuthResponce  Auth = _jWT.GenerateToken(user, roles);
                user.RefreshToken = Auth.RefreshToken;
                user.RefreshTokenExpirationDate = Auth.RefreshTokenExpirationDate;
                await _userManager.UpdateAsync(user); 
                return Ok(new AuthResponce
                {
                    Personname = user.UserName,
                    Email = user.Email,
                    Token = Auth.Token,
                    RefreshToken=Auth.RefreshToken,
                });
            }
            return Unauthorized("Invalid email or password");


        }

        private async Task<ApplicationUser?> FindUserByEmail(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        [HttpGet("Logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return NoContent();
        }


        [Authorize]
        [HttpPost("add-photo")]
        public async Task<IActionResult> uploadphoto(IFormFile file)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);

            var user = await _userManager.Users
                        .FirstOrDefaultAsync(x => x.Id == userId);
            var result = await _photoService.AddPhotoAsync(file);
            if (result.Error != null)
                return BadRequest(result.Error.Message);
            var photo = new UserPhoto
            {
                Url = result.SecureUrl.AbsoluteUri,
                PublicId = result.PublicId,
                IsMain=true,
            };
            user.Photos.Add(photo);
            var resultttt = await UserRepository.SaveAllAsync();

            if (!resultttt)
                return BadRequest("Failed to add photo");

            return Ok(new
            {
                Id = photo.Id,
                Url = photo.Url,
                IsMain = photo.IsMain
            });



        }
        [Authorize]
        [HttpDelete("removeuser-photo")]
        public async Task<IActionResult> removeuserphoto()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);

            var user = await _userManager.Users                        
                        .FirstOrDefaultAsync(x => x.Id == userId);
            string pid = user.Photos.Select(x => x.PublicId).FirstOrDefault();
            var photo = user.Photos?.FirstOrDefault(p => p.PublicId == pid);

            var result = await _photoService.DeletePhotoAsync(pid);
            if (result.Error != null)
                return BadRequest(result.Error.Message);
            user.Photos.Remove(photo);
            var resultttt = await UserRepository.SaveAllAsync();

            if (!resultttt)
                return BadRequest("Failed to remove photo");

            return Ok("removed");         
        }


        [Authorize]
        [HttpGet("getuserdata")]
        public async Task<IActionResult> Getuserdata()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);

            var user = await _userManager.Users   
                        .FirstOrDefaultAsync(x => x.Id == userId);
            var userdata = new userdataDTO
            {
                Address1 = user.Address1,
                Address2 = user.Address2,
                PhoneNumber= user.PhoneNumber,
            };

            return Ok(userdata);
        }

        [Authorize]
        [HttpGet("getuserdatamyprofile")]
        public async Task<IActionResult> Getuserdatamyprofile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);

            var user = await _userManager.Users
                        .FirstOrDefaultAsync(x => x.Id == userId);

            var photo = user.Photos
           .Where(p => p.IsMain == true)   
                .Select(p => p.Url)               
                        .FirstOrDefault();
            var userdata = new UserDto
            {
                Picture = photo,
                Name = user.Name,
                UserName= user.UserName,
                Email= user.Email,
                PhoneNumber = user.PhoneNumber,
                Address1 = user.Address1,
                Address2 = user.Address2,
                City = user.City,
                State = user.State,
                ZipCode = user.ZipCode,
                
            };

            return Ok(userdata);
        }


        [HttpPost("Resetpassword")]
         public async Task<IActionResult> ResetPassword(ResetpasswordDTO resetpassword)
        {
            var user = await _userManager.FindByEmailAsync(resetpassword.Email);
            if (user == null)
            {
                return BadRequest("user not found");
            }
            await _userManager.RemovePasswordAsync(user);
            await _userManager.AddPasswordAsync(user,resetpassword.NewPassword);
            return Ok("password reset");
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponce>> RefreshToken([FromBody] RefreshRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Token) || string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest("Invalid payload");

            ClaimsPrincipal? principal;
            try
            {
                // بتستخدم ValidateLifetime=false داخل GetPrincipalFromJwtToken
                principal = _jWT.GetPrincipalFromJwtToken(request.Token);
            }
            catch
            {
                return Unauthorized("Invalid access token");
            }

            var userIdStr =
                principal.FindFirstValue(ClaimTypes.NameIdentifier) ??
                principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return Unauthorized("Invalid user");

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return Unauthorized("User not found");

            // تحقق من الـRefreshToken المخزّن
            if (user.RefreshToken == null ||
                !string.Equals(user.RefreshToken, request.RefreshToken, StringComparison.Ordinal) ||
                user.RefreshTokenExpirationDate == null ||
                user.RefreshTokenExpirationDate <= DateTime.UtcNow)
            {
                return Unauthorized("Invalid or expired refresh token");
            }

            // ok: نولّد توكنات جديدة (Rotation)
            var roles = await _userManager.GetRolesAsync(user);
            var auth = _jWT.GenerateToken(user, roles);

            user.RefreshToken = auth.RefreshToken;
            user.RefreshTokenExpirationDate = auth.RefreshTokenExpirationDate;

            await _userManager.UpdateAsync(user);

            // رجّع نفس شكل الـAuthResponce اللي بترجّعه في الـLogin
            return Ok(new AuthResponce
            {
                Personname = user.UserName,
                Email = user.Email,
                Token = auth.Token,
                RefreshToken = auth.RefreshToken,
                Expiration = auth.Expiration,
                RefreshTokenExpirationDate = auth.RefreshTokenExpirationDate
            });
        }



        [HttpPost("send")]
        public async Task<IActionResult> Send([FromForm] EmailRequest request, CancellationToken ct)
        {
            await _emailSender.SendAsync(request, ct);
            return Ok(new { message = "Email sent." });
        }


        [HttpPost("send-tokenRP")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordDTO forgetPassword)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByEmailAsync(forgetPassword.Email);
            if (user == null) {
            return Unauthorized();
            }
            var Token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var param = new Dictionary<string, string?> { 
             {"token",Token },
             {"email",forgetPassword.Email}
            };
            var callback = QueryHelpers.AddQueryString(forgetPassword.Clienturi!, param);
            var Message = new EmailRequest
            {
                To = forgetPassword.Email,
                Subject = "Forget Passwor",
                HtmlBody = callback,

            };
            await _emailSender.SendAsync(Message);
            return Ok();
        }


        [HttpPost("RestPassword")]
        public async Task<IActionResult> ResetPassword(ResetpasswordDTOO resetpassword)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = await _userManager.FindByEmailAsync(resetpassword.Email);
            if (user == null)
            {
                return Unauthorized();
            }
            var token = System.Net.WebUtility.UrlDecode(resetpassword.Token).Replace(" ", "+");
            var res =  await _userManager.ResetPasswordAsync(user, token, resetpassword.NewPassword);
            if (!res.Succeeded) {
            return BadRequest();
            }
            return Ok();
        }

        [HttpPost("send-tokenCE")]
        public async Task<IActionResult> ConfirmEmailemailsend(EmailemailsendDTO emailemailsendDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByEmailAsync(emailemailsendDTO.Email);
            if (user == null)
            {
                return Unauthorized();
            }

            if (user.EmailConfirmed == false)
            {
                var Token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var param = new Dictionary<string, string?> {
             {"token",Token },
             {"email",emailemailsendDTO.Email}
            };
                var callback = QueryHelpers.AddQueryString(emailemailsendDTO.Clienturi!, param);
                var Message = new EmailRequest
                {
                    To = emailemailsendDTO.Email,
                    Subject = "Forget Passwor",
                    HtmlBody = callback,

                };
                await _emailSender.SendAsync(Message);
                return Ok();
            }
            return BadRequest("Email is already verified");
        }

        [HttpPost("ConfirmVerifyEmail")]
        public async Task<IActionResult> ConfirmVerifyEmail(EmailConfirmDTO emailConfirm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = await _userManager.FindByEmailAsync(emailConfirm.Email);
            if (user == null)
            {
                return Unauthorized();
            }
            var token = System.Net.WebUtility.UrlDecode(emailConfirm.Token).Replace(" ", "+");
            var res = await _userManager.ConfirmEmailAsync(user, token);
            if (!res.Succeeded)
            {
                return BadRequest();
            }
            return Ok();
        }


        [Authorize]
        [HttpGet("getuserrole")]
        public async Task<IActionResult> GetuserRole()
        {
            var userRoleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRoleClaim == null)
                return Ok("no user found");
            

            return Ok(userRoleClaim);
        }

    }
    } 
