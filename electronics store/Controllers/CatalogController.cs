using electronics_store.Auth;
using electronics_store.Data;
using electronics_store.Interfaces;
using electronics_store.Models;
using electronics_store.Models.Seeding;
using electronics_store.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace electronics_store.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly ICatalogRepository _catalogRepository;

        public CatalogController(ApplicationDbContext dbContext, ICatalogRepository catalogRepository)
        {
            _dbContext = dbContext;
            _catalogRepository = catalogRepository;
        }

        [HttpGet]
        [Route("getAllProduct")]
        public async Task<IActionResult> GetAllProduct()
        {
            var products = await _dbContext.Products
               .Select(p => new
               {
                   productId = p.Id,
                   productName = p.Name,
                   description = p.Description,
                   Price = p.Price,
                   Count = p.Count,
                   CategoryName = p.Category.name
               })
               .ToListAsync();

            return Ok(new { products });
        }

        [HttpPost]
        [Route("getProductById")]
        public async Task<IActionResult> GetProductById(HelperTransferModel model)
        {
            string productId = model.Info1;

            var product = await _dbContext.Products
                .Where(p => p.Id == productId)
                .Select(p => new
                {
                    productId = p.Id,
                    productName = p.Name,
                    description = p.Description,
                    Price = p.Price,
                    Count = p.Count,
                    CategoryName = p.Category.name
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid product Id" });
            }

            return Ok(new { product });
        }

        [HttpPost]
        [Route("getProductFromCategory")]
        public async Task<IActionResult> GetProductFromCategory(HelperTransferModel model)
        {
            string categoryId = model.Info1;
           
            var products = await _dbContext.Products
                .Where(p => p.CategoryId == categoryId)
                .Select(p => new
                {
                    productId = p.Id,
                    productName = p.Name,
                    description = p.Description,
                    Price = p.Price,
                    Count = p.Count,
                    CategoryName = p.Category.name
                })
                .ToListAsync();

            if (products == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid categoryId" });
            }

            return Ok(new { products });
        }


        [HttpGet]
        [Route("getAllCategory")]
        public async Task<IActionResult> GetAllCategory()
        {                         
            var categories = await _dbContext.Categories
                .Include(p => p.products)
                .ToListAsync();

            return Ok(new { categories });
        }

        [HttpGet]
        [Route("getAllNameWithIdCategory")]
        public async Task<IActionResult> GetAllNameWithIdCategory()
        {
            var categories = await _catalogRepository.GetAllCategoriesAsync();
            var categoriesNames = categories
                .Select(c => new { name = c.name, id = c.Id });

            return Ok(new { categoriesNames });
        }
    }
}
