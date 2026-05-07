using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase.Core.DTOS;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Infrastructure.DBcontext;
using ShopEase.Infrastructure.Repository;

namespace ECommerceLite.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        public Irepository<Category> _categoryRepository { get; set; }
        public ApplicationDBcontext _context;
        public IPhotoService _photoService;

        public CategoriesController(Irepository<Category> categoryRepository, ApplicationDBcontext context, IPhotoService photoService)
        {
            _categoryRepository = categoryRepository;
            _context = context;
            _photoService = photoService;
        }
        [AllowAnonymous]
        [HttpGet("ListAllCategories")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<IActionResult> Listcategories()
        {
            var res = await _categoryRepository.GetAllAsync();


            var listCategoriesDTO = res.Select(category => new ListcategoriesDTO
            {
                Id = category.Id,
                Name = category.Name,
                Image = category.Images?
                          .Select(p => new CategoryPhotoDTO
                       {
                       PublicId = p.Url
                                                    })
                             .FirstOrDefault()
                       }).ToList();

            return Ok(listCategoriesDTO);
        }
            [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ResponseCache(CacheProfileName = "D30")]

        public async Task<ActionResult<ListcategoriesDTO>> Getonecategory(int id)
        {
            var item = await _categoryRepository.GetBasedOnConditionAsync(x => x.Id == id);
            if (item == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }
            var cat = new ListcategoriesDTO
            {
                Id = item.Id,
                Name = item.Name,
            };
            return Ok(cat);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddCategories")]
        public async Task<ActionResult> Addcategorie(AddcategorieDTO addcategorieDTO)
        {
            if (!ModelState.IsValid) { 
                return BadRequest(ModelState); }
            Category cat = new Category
                {
                    Name = addcategorieDTO.Name,
                };
                await _categoryRepository.AddAsync(cat);
                var catDTO=new ListcategoriesDTO
                {
                   Id = cat.Id,
                   Name = cat.Name,
                };
            return CreatedAtAction(nameof(Getonecategory), new { id = cat.Id }, catDTO);
            
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("add-photo")]
        public async Task<IActionResult> AddCategoryPhoto(int catId, IFormFile file)
        {
            var category = await _categoryRepository.GetByIdAsync(catId);

            if (category == null) return NotFound("category not found");

            var result = await _photoService.AddPhotoAsync(file);
            if (result.Error != null) return BadRequest(result.Error.Message);

            var photo = new CategoryPhoto
            {
                Url = result.SecureUrl.AbsoluteUri,
                PublicId = result.PublicId,
                CategoryId = category.Id,
                IsMain=true,

            };

            category.Images.Add(photo);
            await _context.SaveChangesAsync();

            return Ok(photo);
        }
    }
}

        
    
