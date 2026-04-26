using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetRecommendedProducts(int? userId, IEnumerable<Product> allProducts);
    Task<bool> IsProductAvailable(int productId, int quantity);
    Task UpdateProductStock(int productId, int quantityChange);
}
