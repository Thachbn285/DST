using DoEcommerce.Application.Commands;
using DoEcommerce.Application.DTOs;
using DoEcommerce.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders([FromQuery] int? userId = null)
    {
        if (userId.HasValue)
        {
            var userOrders = await _mediator.Send(new GetOrdersByUserIdQuery { UserId = userId.Value });
            return Ok(userOrders);
        }

        var allOrders = await _mediator.Send(new GetAllOrdersQuery());
        return Ok(allOrders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery { Id = id });
        
        if (order == null)
            return NotFound();

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateOrder(CreateOrderCommand command)
    {
        var orderId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetOrder), new { id = orderId }, orderId);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusCommand command)
    {
        if (id != command.OrderId)
            return BadRequest();

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        await _mediator.Send(new CancelOrderCommand { OrderId = id });
        return NoContent();
    }
}
