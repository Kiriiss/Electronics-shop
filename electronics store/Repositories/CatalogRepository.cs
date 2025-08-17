using electronics_store.Data;
using electronics_store.Interfaces;
using electronics_store.Models;
using Microsoft.EntityFrameworkCore;

namespace electronics_store.Repositories
{
    public class CatalogRepository : ICatalogRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CatalogRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Метод из AdminController
        public void CreateProduct(string name, string description, int price, int count, Category category, string categoryId)
        {
            var product = new Product
            {
                Id = Guid.NewGuid().ToString(), // Предполагается, что Id — строка
                Name = name,
                Description = description,
                Price = price,
                Count = count,
                CategoryId = categoryId,
                Category = category
            };

            _dbContext.Products.Add(product);
            _dbContext.SaveChanges();
        }

        public async Task<List<object>> GetAllProductsAsync()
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

            return products.Cast<object>().ToList();
        }

        public async Task<object> GetProductByIdAsync(string productId)
        {
            return await _dbContext.Products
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
        }

        public async Task<List<object>> GetProductsByCategoryAsync(string categoryId)
        {
            return await _dbContext.Products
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
                .ToListAsync<object>();
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _dbContext.Categories
                .Include(p => p.products)
                .ToListAsync();
        }


    }
}
