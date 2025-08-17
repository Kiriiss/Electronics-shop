using electronics_store.Models;

namespace electronics_store.Interfaces
{
    public interface ICatalogRepository
    {
        void CreateProduct(string name, string description, int price, int count, Category category, string categoryId);

        // Методы для CatalogController
        Task<List<object>> GetAllProductsAsync();
        Task<object> GetProductByIdAsync(string productId);
        Task<List<object>> GetProductsByCategoryAsync(string categoryId);
        Task<List<Category>> GetAllCategoriesAsync();
    }
}
