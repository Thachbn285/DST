using MediatR;

namespace DoEcommerce.Application.Commands;

public class AddToCartCommand : IRequest
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class RemoveFromCartCommand : IRequest
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
}

public class UpdateCartItemCommand : IRequest
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class ClearCartCommand : IRequest
{
    public int UserId { get; set; }
}
