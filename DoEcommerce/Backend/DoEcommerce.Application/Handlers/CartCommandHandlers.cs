using DoEcommerce.Application.Commands;
using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using MediatR;

namespace DoEcommerce.Application.Handlers;

public class CartCommandHandlers :
    IRequestHandler<AddToCartCommand>,
    IRequestHandler<RemoveFromCartCommand>,
    IRequestHandler<UpdateCartItemCommand>,
    IRequestHandler<ClearCartCommand>
{
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartCommandHandlers(
        IShoppingCartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {request.ProductId} not found");

        if (!product.CanPurchase(request.Quantity))
            throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart == null)
        {
            cart = new ShoppingCart(request.UserId);
            cart = await _cartRepository.AddAsync(cart);
        }

        cart.AddItem(new CartItem(cart.Id, product.Id, request.Quantity, product.Price));
        await _cartRepository.UpdateAsync(cart);
    }

    public async Task Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart == null)
            throw new KeyNotFoundException($"Cart for user {request.UserId} not found");

        cart.RemoveItem(request.ProductId);
        await _cartRepository.UpdateAsync(cart);
    }

    public async Task Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {request.ProductId} not found");

        if (!product.CanPurchase(request.Quantity))
            throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart == null)
            throw new KeyNotFoundException($"Cart for user {request.UserId} not found");

        cart.UpdateItemQuantity(request.ProductId, request.Quantity);
        await _cartRepository.UpdateAsync(cart);
    }

    public async Task Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart == null)
            throw new KeyNotFoundException($"Cart for user {request.UserId} not found");

        cart.Clear();
        await _cartRepository.UpdateAsync(cart);
    }
}
