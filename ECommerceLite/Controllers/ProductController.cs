using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Core.DTOS;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Core.Models.usermodels;
using ShopEase.Infrastructure.DBcontext;
using ShopEase.Infrastructure.Repository;
using System.Threading.Tasks;

namespace ECommerceLite.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public Irepository<Product> Rep { get; set; }
        public ApplicationDBcontext _context;
        public IPhotoService _photoService;
        public ProductController(Irepository<Product> rep, ApplicationDBcontext context, IPhotoService photoService)
        {
            Rep = rep;
            _context = context;
            _photoService = photoService;
        }



        [AllowAnonymous]
        [HttpGet("get-all")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<ActionResult<IEnumerable<ProductgetallDTO>>> GetAll(int pagesize = 9, int pagenumber = 1)
        {
            var products = await Rep.GetAllAsync(pagesize: pagesize, pagenumber: pagenumber);



            var productDtos = products.Select(item => new ProductgetallDTO
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                CategoryId = item.CategoryId,
                Images = item.Images?.Select(img => new ProductImage
                {
                    Id = img.Id,
                    Url = img.Url,
                    PublicId = img.PublicId,
                    IsMain = img.IsMain,
                    ProductId = img.ProductId,
                }).ToList()
            }).ToList();

            return Ok(productDtos);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ResponseCache(CacheProfileName = "D30")]


        public async Task<ActionResult<ProductgetallDTO>> Getone(int id)
        {
            var item = await Rep.GetBasedOnConditionAsync(x => x.Id == id);
          
            if (item == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }
            var prod = new ProductgetallDTO
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                CategoryId = item.CategoryId,
                Images = item.Images?.Select(img => new ProductImage
                {
                    Id = img.Id,
                    Url = img.Url,
                    PublicId = img.PublicId,
                    IsMain = img.IsMain,
                    ProductId = img.ProductId,
                }).ToList()
            };
            return Ok(prod);
        }
        [AllowAnonymous]
        [HttpGet("catid/{catid:int}")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<ActionResult<IEnumerable<ProductgetallDTO>>> Getbasedoncategoryid(int catid, int pagesize = 9, int pagenumber = 1)
        {
            var prod = await Rep.GetBasedOnConditionListAsync(x => x.CategoryId == catid, pagesize: pagesize, pagenumber: pagenumber);

            if (!prod.Any())
            {
                return NotFound($"No products found for Category ID {catid}.");
            }

            var products = prod.Select(item => new ProductgetallDTO
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                Images = item.Images?.Select(img => new ProductImage
                {
                    Id = img.Id,
                    Url = img.Url,
                    PublicId = img.PublicId,
                    IsMain = img.IsMain,
                    ProductId = img.ProductId
                }).ToList()
            }).ToList();

            return Ok(products);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("addproduct")]
        public async Task<ActionResult<Product>> Addproduct(ProductpostDto productpostDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Product prod = new Product
            {
                Name = productpostDto.Name,
                Description = productpostDto.Description,
                Price = productpostDto.Price,
                CategoryId = productpostDto.CategoryId,
            };
            var prd = await Rep.AddAsync(prod);

            var prodDto = new ProductgetallDTO
            {
                Id = prd.Id,
                Name = prd.Name,
                Description = prd.Description,
                Price = prd.Price,
                CategoryId = prd.CategoryId
            };
            return CreatedAtAction(nameof(Getone), new { id = prd.Id }, prodDto);
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("Editprod/{id:int}")]
        public async Task<ActionResult<Product>> Editproduct(int id, ProductEditDTO updatedDto)
        {
            var prod = await Rep.GetBasedOnConditionAsync(x => x.Id == id);
            if (prod == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }
            prod.Name = updatedDto.Name;
            prod.Description = updatedDto.Description;
            prod.Price = updatedDto.Price;
            prod.CategoryId = updatedDto.CategoryId;

            var updatedProd = await Rep.UpdateAsync(prod);

            return Ok(updatedProd);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("Deleteprod/{id:int}")]
        public async Task<ActionResult> Deleteproduct(int id)
        {
            var prod = await Rep.GetBasedOnConditionAsync(x => x.Id == id);
            if (prod == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }
            var prddeleted = await Rep.RemoveAsync(prod);
            return Ok("done");
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("{productId}/add-photo")]
        public async Task<IActionResult> AddProductPhoto(int productId, IFormFile file)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null) return NotFound("Product not found");

            var result = await _photoService.AddPhotoAsync(file);
            if (result.Error != null) return BadRequest(result.Error.Message);

            var photo = new ProductImage
            {
                Url = result.SecureUrl.AbsoluteUri,
                PublicId = result.PublicId,
                ProductId = product.Id
            };

            product.Images.Add(photo);
            await _context.SaveChangesAsync();

            return Ok(photo);
        }


        [AllowAnonymous]
        [HttpGet("get-allsearch")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<ActionResult<IEnumerable<ProductgetallDTO>>> GetAllSearch([FromQuery] string name)
        {
            var nametolowr = name.ToLower().Trim(' ').Replace(" ", "");
            var productssss = await Rep.GetAllAsync();

            var products = productssss.Where(p => p.Name.ToLower().Trim(' ').Replace(" ", "").Contains(nametolowr)
            || p.Description.ToLower().Trim().Replace(" ", "").Contains(nametolowr)
            ).ToList();

            if (products == null || !products.Any())
                return NotFound($"No products found matching '{name}'");


            var productDtos = products.Select(item => new ProductgetallDTO
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                CategoryId = item.CategoryId,
                Images = item.Images?.Select(img => new ProductImage
                {
                    Id = img.Id,
                    Url = img.Url,
                    PublicId = img.PublicId,
                    IsMain = img.IsMain,
                    ProductId = img.ProductId,
                }).ToList()
            }).ToList();

            return Ok(productDtos);
        }


        [AllowAnonymous]
        [HttpGet("get-allsort/{catid:int}/{filter:alpha}")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<ActionResult<IEnumerable<ProductgetallDTO>>> GetAllsort(int catid, string filter, int pagesize = 9, int pagenumber = 1) {


            var productssss = await Rep.GetAllAsync(pagesize: pagesize, pagenumber: pagenumber);

            if (catid != 0) {
                productssss = await Rep.GetBasedOnConditionListAsync(x => x.CategoryId == catid, pagesize: pagesize, pagenumber: pagenumber);
                if (productssss == null || !productssss.Any())
                    return NotFound($"No products found matching '{catid}'");
            }
                
            if (filter == "hl")
            {
                productssss = productssss.OrderByDescending(p => p.Price).ToList();

            }

            if (filter == "lh")
            {
                productssss = productssss.OrderBy(p => p.Price).ToList();

            }

            var productDtos = productssss.Select(item => new ProductgetallDTO
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                CategoryId = item.CategoryId,
                Images = item.Images?.Select(img => new ProductImage
                {
                    Id = img.Id,
                    Url = img.Url,
                    PublicId = img.PublicId,
                    IsMain = img.IsMain,
                    ProductId = img.ProductId,
                }).ToList()
            }).ToList();

            return Ok(productDtos);
        }
    }

    }

