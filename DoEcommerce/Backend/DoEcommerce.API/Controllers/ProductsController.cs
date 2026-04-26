using DoEcommerce.Application.Commands;
using DoEcommerce.Application.DTOs;
using DoEcommerce.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
        [FromQuery] string? category = null,
        [FromQuery] string? search = null)
    {
        if (!string.IsNullOrEmpty(category))
        {
            var productsByCategory = await _mediator.Send(new GetProductsByCategoryQuery { Category = category });
            return Ok(productsByCategory);
        }

        if (!string.IsNullOrEmpty(search))
        {
            var searchResults = await _mediator.Send(new SearchProductsQuery { SearchTerm = search });
            return Ok(searchResults);
        }

        var allProducts = await _mediator.Send(new GetAllProductsQuery());
        return Ok(allProducts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery { Id = id });
        
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateProduct(CreateProductCommand command)
    {
        var productId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProduct), new { id = productId }, productId);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPatch("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, UpdateProductStockCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _mediator.Send(new DeleteProductCommand { Id = id });
        return NoContent();
    }
}
