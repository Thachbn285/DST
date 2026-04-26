using DoEcommerce.Client.Models;
using System.Net.Http.Json;

namespace DoEcommerce.Client.Services;

public class CartService : ICartService
{
    private readonly HttpClient _httpClient;

    public CartService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ShoppingCart> GetCartAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/carts/{userId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ShoppingCart>() ?? new ShoppingCart();
            }
            return new ShoppingCart();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting cart: {ex.Message}");
            return new ShoppingCart();
        }
    }

    public async Task AddToCartAsync(int userId, int productId, int quantity)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/carts/items", new { UserId = userId, ProductId = productId, Quantity = quantity });
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding to cart: {ex.Message}");
        }
    }

    public async Task RemoveFromCartAsync(int userId, int productId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/carts/items?userId={userId}&productId={productId}");
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing from cart: {ex.Message}");
        }
    }

    public async Task UpdateCartItemAsync(int userId, int productId, int quantity)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync("api/carts/items", new { UserId = userId, ProductId = productId, Quantity = quantity });
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating cart item: {ex.Message}");
        }
    }

    public async Task ClearCartAsync(int userId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/carts/{userId}");
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error clearing cart: {ex.Message}");
        }
    }
}
