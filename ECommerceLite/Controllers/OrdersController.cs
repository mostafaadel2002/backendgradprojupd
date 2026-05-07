using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Core.DTOS;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Infrastructure.DBcontext;
using System;
using System.Security.Claims;

namespace ECommerceLite.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        public Irepository<Order> ordersRep { get; set; }
        private readonly ICartRepository cartRepository;
        public Irepository<Product> Rep { get; set; }

        public IOrederRepository ordersReposfocused { get; set; }



        public OrdersController(Irepository<Order> ordersRep, Irepository<Product> rep, IOrederRepository ordersReposfocused, ICartRepository cartRepository)
        {
            this.ordersRep = ordersRep;
            Rep = rep;
            this.ordersReposfocused = ordersReposfocused;
            this.cartRepository = cartRepository;
        }

        [HttpPost("placeOrder")]
        public async Task<ActionResult> PostOrder()
        {
           
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);

            Order ord = new Order()
            {
                UserId = userId,
                
                OrderItems = new List<OrderItem>()
            };

            var cart = await cartRepository.GetCartAsync(userIdClaim);
            if (cart == null) {
                return BadRequest("no cart item found");
            }
            decimal totalprice = 0;
            foreach (var orderitem in cart.CartItems)
            {
                Product prod = await Rep.GetByIdAsync(orderitem.ProductId);
                if (prod == null)
                    return BadRequest("Product with ID  not found.");

                var orderitemmmm = new OrderItem()
                {
                    ProductId = orderitem.ProductId,
                    Quantity = orderitem.Quantity,
                    Price = prod.Price,
                    ProductName = prod.Name,
                };

                var quantit = orderitem.Quantity;
                totalprice += prod.Price * quantit;
                ord.OrderItems.Add(orderitemmmm);
            }

            ord.TotalAmount = totalprice;
             await ordersRep.AddAsync(ord);

            await cartRepository.DeleteCartAsync(userIdClaim);
            var dto = new OrderDto
            {
                Id = ord.Id,
                UserId = userIdClaim,
                TotalAmount = ord.TotalAmount,
                OrderDate = ord.OrderDate
            };

            return Ok(dto);

        }

        [HttpGet("byid")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<ActionResult> GetUserorders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);
            var listoforders=  await ordersReposfocused.GetUserorderss(userId);           
            var orderr = listoforders.Select(x => new orderreturnDTO
            {
                Id = x.Id,
                UserId = userIdClaim,
                TotalAmount = x.TotalAmount,
                OrderDate = x.OrderDate,
                OrderItems = x.OrderItems.Select(y => new OrderItemDTO
                {
                    ProductId = y.ProductId,
                    Quantity = y.Quantity,
                    ProductName=y.ProductName,
                    TotalPrice1=y.Price*y.Quantity
                    

                }).ToList()
            }).ToList(); 



            return Ok(orderr);
        }



        [Authorize(Roles = "Admin")]
        [HttpGet("Getallorders")]
        [ResponseCache(CacheProfileName = "D30")]

        public async  Task<ActionResult> Getallorders()
        {
            var orders = await ordersReposfocused.GetAllAsyncorder();
            var getallordersDTO = orders.Select(item => new GetallordersDTO
            {
                Id = item.Id,
                UserId = item.UserId,
                OrderDate = item.OrderDate, 
                TotalAmount = item.TotalAmount,
                OrderItems = item.OrderItems?.Select(data => new OrderItemDTO
                {
                    ProductId = data.ProductId,
                    Quantity= data.Quantity,
                }).ToList()
            }).ToList();  
            return Ok(getallordersDTO);
        }

    }
}
