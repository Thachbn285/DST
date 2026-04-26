using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class ShoppingCart : BaseEntity
{
    public int UserId { get; private set; }
    public User? User { get; private set; }

    // Navigation properties
    public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();

    private ShoppingCart() { } // EF Core constructor

    public ShoppingCart(int userId)
    {
        UserId = userId;
    }

    public void AddItem(CartItem item)
    {
        var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + item.Quantity);
        }
        else
        {
            Items.Add(item);
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveItem(int productId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            Items.Remove(item);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void UpdateItemQuantity(int productId, int newQuantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            if (newQuantity <= 0)
            {
                Items.Remove(item);
            }
            else
            {
                item.UpdateQuantity(newQuantity);
            }
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void Clear()
    {
        Items.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal GetTotalAmount()
    {
        return Items.Sum(item => item.TotalPrice);
    }

    public int GetTotalItems()
    {
        return Items.Sum(item => item.Quantity);
    }
}
