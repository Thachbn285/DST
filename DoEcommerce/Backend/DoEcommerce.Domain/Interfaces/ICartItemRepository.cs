using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface ICartItemRepository
{
    Task<CartItem?> GetByIdAsync(int id);
    Task<IEnumerable<CartItem>> GetByCartIdAsync(int cartId);
    Task<CartItem> AddAsync(CartItem cartItem);
    Task UpdateAsync(CartItem cartItem);
    Task DeleteAsync(int id);
    Task DeleteByCartIdAsync(int cartId);
}
