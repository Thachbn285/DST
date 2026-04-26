using DoEcommerce.Client.Models;

namespace DoEcommerce.Client.Services;

public interface ICartService
{
    Task<ShoppingCart> GetCartAsync(int userId);
    Task AddToCartAsync(int userId, int productId, int quantity);
    Task RemoveFromCartAsync(int userId, int productId);
    Task UpdateCartItemAsync(int userId, int productId, int quantity);
    Task ClearCartAsync(int userId);
}
