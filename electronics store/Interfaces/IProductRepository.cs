using electronics_store.Models;

namespace electronics_store.Interfaces
{
    public interface IProductRepository
    {
        public Task createProduct(string Name, string Description, int Price, int Count, Category category, string CategoryId);
        public Task updateProduct(Product existProduct,string Name, string Description, int Price, int Count, Category category, string CategoryId);
        public Task deleteProduct(string id);
        public IEnumerable<Product> getAllProducts();

    }
}
