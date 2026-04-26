using DoEcommerce.Application.Commands;
using DoEcommerce.Application.DTOs;
using DoEcommerce.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<ShoppingCartDto>> GetCart(int userId)
    {
        var cart = await _mediator.Send(new GetCartByUserIdQuery { UserId = userId });
        
        if (cart == null)
            return NotFound();

        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(AddToCartCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("items")]
    public async Task<IActionResult> RemoveFromCart(RemoveFromCartCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPut("items")]
    public async Task<IActionResult> UpdateCartItem(UpdateCartItemCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> ClearCart(int userId)
    {
        await _mediator.Send(new ClearCartCommand { UserId = userId });
        return NoContent();
    }
}
