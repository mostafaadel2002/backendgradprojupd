using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Core.DTOS;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Core.Models.usermodels;
using System.Security.Claims;

namespace ECommerceLite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly Irepository<Review> _ReviewRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(Irepository<Review> reviewRepository, UserManager<ApplicationUser> userManager)
        {
            _ReviewRepository = reviewRepository;
            _userManager = userManager;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddReview(AddreviewDTO addreview)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();
            Guid userId = Guid.Parse(userIdClaim);

            var user = _userManager.Users.FirstOrDefault(p => p.Id == userId);
            var photo = user.Photos
           .Where(p => p.IsMain == true)
                .Select(p => p.Url)
                        .FirstOrDefault();

            if (user == null)
            {
                return Unauthorized();
            }

            if (addreview.Rating < 1 || addreview.Rating > 5)
                return BadRequest("Rating must be between 1 and 5.");

            if (!addreview.ProductId.HasValue || addreview.ProductId == 0)
            {
                Review revv = new Review()
                {
                    Image=photo,
                    UserName = user.UserName,
                    UserId = userId,
                    Rating = addreview.Rating,
                    Comment = addreview.Comment,
                    ProductId = null,
                    IsProjectReview = true,

                };
                await _ReviewRepository.AddAsync(revv);
                return Ok();
            }

            var productId = addreview.ProductId.Value;


            var already = await _ReviewRepository
                .AnyAsync(r => r.UserId == userId && r.ProductId == productId);

            if (already)
                return BadRequest("You already reviewed this product.");




            var orderItem = user.Orders
                .SelectMany(o => o.OrderItems)
                .FirstOrDefault(oi => oi.ProductId == addreview.ProductId);

            if (orderItem == null)
            {
                return BadRequest("You can’t submit a review to this product until you buy it");
            }

            Review rev = new Review()
            {
                Image = photo,
                UserName = user.UserName,
                UserId = userId,
                Rating = addreview.Rating,
                Comment = addreview.Comment,
                IsProjectReview = false,
                ProductId = addreview.ProductId,

            };
            await _ReviewRepository.AddAsync(rev);
            return Ok();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> getReviews(int id, int pagesize , int pagenumber)
        {
            if ( id == 0)
            {
                var Reviewss = await _ReviewRepository.GetBasedOnConditionListAsync(p => p.IsProjectReview == true, pagesize: pagesize, pagenumber: pagenumber);
                var revvv = Reviewss.Select(p => new GetreviewDTO
                {
                    Image=p.Image,
                    Id = p.Id,
                    UserName = p.UserName,
                    Comment = p.Comment,
                    IsProjectReview = p.IsProjectReview,
                    Rating = p.Rating,
                    CreatedAt = p.CreatedAt,
                }).ToList();
                return Ok(revvv);
            }
                var Reviews = await _ReviewRepository.GetBasedOnConditionListAsync(p=> p.ProductId==id);
            var revv = Reviews.Select(p=> new GetreviewDTO
            {
                Image = p.Image,
                Id = p.Id,
                UserName = p.UserName,
                Comment = p.Comment,
                IsProjectReview = p.IsProjectReview,
                Rating= p.Rating,
                CreatedAt = p.CreatedAt,
            }).ToList();
            return Ok(revv);
        }
    }
}
