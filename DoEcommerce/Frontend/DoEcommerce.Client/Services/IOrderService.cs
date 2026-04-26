using DoEcommerce.Client.Models;

namespace DoEcommerce.Client.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllOrdersAsync();
    Task<Order?> GetOrderByIdAsync(int id);
    Task<List<Order>> GetOrdersByUserIdAsync(int userId);
    Task<int> CreateOrderAsync(CreateOrderCommand command);
}

public class CreateOrderCommand
{
    public int UserId { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
}
