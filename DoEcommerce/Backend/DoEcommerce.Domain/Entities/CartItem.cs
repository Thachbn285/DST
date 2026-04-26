using DoEcommerce.Domain.Common;

namespace DoEcommerce.Domain.Entities;

public class CartItem : BaseEntity
{
    public int ShoppingCartId { get; private set; }
    public ShoppingCart? ShoppingCart { get; private set; }
    public int ProductId { get; private set; }
    public Product? Product { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    private CartItem() { } // EF Core constructor

    public CartItem(int shoppingCartId, int productId, int quantity, decimal unitPrice)
    {
        ShoppingCartId = shoppingCartId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public void UpdateQuantity(int newQuantity)
    {
        Quantity = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUnitPrice(decimal newPrice)
    {
        UnitPrice = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }
}
