using electronics_store.Auth;
using electronics_store.Models.ViewModels;
using electronics_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using electronics_store.Data;
using electronics_store.Interfaces;
using Microsoft.AspNetCore.Identity;
using electronics_store.Models.Seeding;

namespace electronics_store.Controllers
{
    [ApiController]
    [Route("[controller]")]
    //[Authorize(Roles = "Admin")]
    public class AdminController :ControllerBase
    {

        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly IProductRepository _productRepository;
        public AdminController(UserManager<User> userManager, ApplicationDbContext dbContext, IProductRepository productRepository)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _productRepository = productRepository;
        }

        [HttpPost]
        [Route("updateOrCreateProduct")]
        public async Task<IActionResult> UpdateOrCreateProduct(HelperTransferModel model)
        {
            string productId = model.Info1;
            string name = model.Info2;
            string description = model.Info3;
            int price = model.Number1;
            int count = model.Number2;
            string categoryId = model.Info4;

            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);

            if (category == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid category Id" });
            }

            if (productId == "newProduct")
            {
                await _productRepository.createProduct(name, description, price, count, category, category.Id);

                return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = $"successful created product" });
            }
            else
            {
                var existProduct = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId);
                if (existProduct == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid product Id" });
                }

                await _productRepository.updateProduct(existProduct, name, description, price, count, category, category.Id);

                return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful updated product" });
            }
        }

        [HttpPost]
        [Route("updateOrCreateCategory")]
        public async Task<IActionResult> UpdateOrCreateCategory(HelperTransferModel model)
        {
            string categoryId = model.Info1;
            string name = model.Info2;
            string description = model.Info3;

            if (categoryId == "newCategory")
            {
                var increments = _dbContext.Increments.First();
                increments.intCategory += 1;
                int newCategoryId = increments.intCategory;

                var newCategory = new Category
                {
                    Id = newCategoryId.ToString(),
                    name = name,
                    description = description,
                };

                await _dbContext.Categories.AddAsync(newCategory);
                await _dbContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful created category" });
            }
            else
            {
                var existCategory = await _dbContext.Categories.FirstOrDefaultAsync(p => p.Id == categoryId);
                if (existCategory == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid category Id" });
                }

                existCategory.name = name;
                existCategory.description = description;

                await _dbContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful updated category" });
            }
        }

        [HttpPost]
        [Route("deleteProduct")]
        public async Task<IActionResult> DeleteProduct(HelperTransferModel model)
        {

            string productId = model.Info1;
            var product = await _dbContext.Products.FirstOrDefaultAsync(o => o.Id == productId);
            if (product == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid productId" });
            }

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful deleted product" });
        }

        [HttpPost]
        [Route("deleteCategory")]
        public async Task<IActionResult> DeleteCategory(HelperTransferModel model)
        {

            string categoryId = model.Info1;
            var category = await _dbContext.Categories.FirstOrDefaultAsync(o => o.Id == categoryId);
            if (category == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid categoryId" });
            }

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful deleted category" });
        }

        [HttpGet]
        [Route("getAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userManager.Users
                .Include(b => b.Basket)
                    .ThenInclude(b=>b.BasketItems)
                        .ThenInclude(p=>p.Product)
                .ToListAsync();
            return Ok(new { users });
        }
    }
}
