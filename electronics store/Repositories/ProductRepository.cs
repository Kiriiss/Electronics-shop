using electronics_store.Data;
using electronics_store.Interfaces;
using electronics_store.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;
using System;
using System.Threading.Tasks;
namespace electronics_store.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public readonly ApplicationDbContext _dbContext;

        public ProductRepository(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task createProduct(string Name, string Description, int Price, int Count, Category category, string CategoryId)
        {
            var increments = _dbContext.Increments.First();
            if (increments == null)
            {
                throw new Exception("Increments record not found.");
            }
            increments.incProdcut += 1;

            _dbContext.Increments.Update(increments);

            int newProductId = increments.incProdcut;
            Console.WriteLine($"Increments.Id = {increments.Id}");

            var product = new Product
            {
                Id = newProductId.ToString(),
                Name = Name,
                Description = Description,
                Price = Price,
                Count = Count,
                Category = category,
                CategoryId = category.Id

            };

            await _dbContext.Products.AddAsync(product);
            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Ошибка при сохранении:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
                Console.WriteLine(ex.StackTrace);
            }

        }



        public IEnumerable<Product> getAllProducts()
        {
            var products = _dbContext.Products.ToList();

            return products;
        }



        public async Task deleteProduct(string id)
        {
            throw new NotImplementedException();
        }

        public async Task updateProduct(Product existProduct, string Name, string Description, int Price, int Count, Category category, string CategoryId)
        {
            existProduct.Name = Name;
            existProduct.Description = Description;
            existProduct.Price = Price;
            existProduct.Count = Count;
            existProduct.Category = category;
            existProduct.CategoryId = category.Id;

            await _dbContext.SaveChangesAsync();
        }


    }
}
