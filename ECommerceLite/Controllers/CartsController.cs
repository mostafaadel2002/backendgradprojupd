using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using System.Security.Claims;


namespace ECommerceLite.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        public readonly ICartRepository cartRepository;

        public CartsController(ICartRepository cartRepository)
        {
            this.cartRepository = cartRepository;
        }
    
    
         [HttpGet]
        public async Task<ActionResult<Cartt>> GetCartById()
        {
            var userid =
    User.FindFirst(ClaimTypes.NameIdentifier)?.Value
    ?? User.FindFirst("sub")?.Value;

            if (userid == null)
            {
                return Unauthorized("noooooooo");
            }
            var cart = await cartRepository.GetCartAsync(userid);

            return Ok(cart ?? new Cartt { Id = userid });
        }


        [HttpPost]
        public async Task<ActionResult<Cartt>> UpdateCart(Cartt cart)
        {
            var userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userid == null)
            {
                return Unauthorized();
            }
            var updatedCart = await cartRepository.SetCartAsync(cart, userid);

            if (updatedCart == null) return BadRequest("Problem with cart");

            return updatedCart;
        }

           [HttpDelete]
           public async Task<ActionResult> DeleteCart()
        {
            var userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userid == null)
            {
                return Unauthorized();
            }
            var result = await cartRepository.DeleteCartAsync(userid);

            if (!result) return BadRequest("Problem deleting cart");

            return Ok(); 
        }



    }
}
