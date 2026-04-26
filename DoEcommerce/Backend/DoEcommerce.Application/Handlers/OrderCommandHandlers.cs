using DoEcommerce.Application.Commands;
using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using MediatR;

namespace DoEcommerce.Application.Handlers;

public class OrderCommandHandlers :
    IRequestHandler<CreateOrderCommand, int>,
    IRequestHandler<UpdateOrderStatusCommand>,
    IRequestHandler<CancelOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public OrderCommandHandlers(
        IOrderRepository orderRepository,
        IShoppingCartRepository cartRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty");

        var order = new Order(request.UserId, request.ShippingAddress, request.PaymentMethod);

        foreach (var cartItem in cart.Items)
        {
            var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {cartItem.ProductId} not found");

            if (!product.CanPurchase(cartItem.Quantity))
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

            order.AddItem(new OrderItem(order.Id, product.Id, cartItem.Quantity, product.Price));
        }

        var createdOrder = await _orderRepository.AddAsync(order);

        // Clear the cart after successful order creation
        cart.Clear();
        await _cartRepository.UpdateAsync(cart);

        return createdOrder.Id;
    }

    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new KeyNotFoundException($"Order with ID {request.OrderId} not found");

        if (Enum.TryParse<OrderStatus>(request.NewStatus, true, out var status))
        {
            order.UpdateStatus(status);
        }
        else
        {
            throw new ArgumentException($"Invalid order status: {request.NewStatus}");
        }
        
        await _orderRepository.UpdateAsync(order);
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new KeyNotFoundException($"Order with ID {request.OrderId} not found");

        order.Cancel();
        await _orderRepository.UpdateAsync(order);
    }
}
