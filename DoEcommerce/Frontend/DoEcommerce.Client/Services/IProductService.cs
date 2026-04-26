using DoEcommerce.Client.Models;

namespace DoEcommerce.Client.Services;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<List<Product>> GetProductsByCategoryAsync(string category);
    Task<List<Product>> SearchProductsAsync(string searchTerm);
}
