using MediatR;

namespace DoEcommerce.Application.Commands;

public class CreateOrderCommand : IRequest<int>
{
    public int UserId { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
}

public class UpdateOrderStatusCommand : IRequest
{
    public int OrderId { get; set; }
    public string NewStatus { get; set; }
}

public class CancelOrderCommand : IRequest
{
    public int OrderId { get; set; }
}
