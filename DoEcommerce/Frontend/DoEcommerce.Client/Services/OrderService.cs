using DoEcommerce.Client.Models;
using System.Net.Http.Json;

namespace DoEcommerce.Client.Services;

public class OrderService : IOrderService
{
    private readonly HttpClient _httpClient;

    public OrderService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/orders");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<Order>>() ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting orders: {ex.Message}");
            return new List<Order>();
        }
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/orders/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Order>();
            }
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting order {id}: {ex.Message}");
            return null;
        }
    }

    public async Task<List<Order>> GetOrdersByUserIdAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/orders?userId={userId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<Order>>() ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting orders for user {userId}: {ex.Message}");
            return new List<Order>();
        }
    }

    public async Task<int> CreateOrderAsync(CreateOrderCommand command)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/orders", command);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating order: {ex.Message}");
            throw;
        }
    }
}
