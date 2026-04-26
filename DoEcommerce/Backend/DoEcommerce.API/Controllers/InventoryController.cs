using Microsoft.AspNetCore.Mvc;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryController(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var inventory = await _inventoryRepository.GetAllAsync();
        return Ok(inventory);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var inventory = await _inventoryRepository.GetActiveAsync();
        return Ok(inventory);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(int productId)
    {
        var inventory = await _inventoryRepository.GetByProductAsync(productId);
        return Ok(inventory);
    }

    [HttpGet("warehouse/{warehouseId}")]
    public async Task<IActionResult> GetByWarehouse(int warehouseId)
    {
        var inventory = await _inventoryRepository.GetByWarehouseAsync(warehouseId);
        return Ok(inventory);
    }

    [HttpGet("product/{productId}/warehouse/{warehouseId}")]
    public async Task<IActionResult> GetByProductAndWarehouse(int productId, int warehouseId)
    {
        var item = await _inventoryRepository.GetByProductAndWarehouseAsync(productId, warehouseId);
        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var inventory = await _inventoryRepository.GetLowStockAsync();
        return Ok(inventory);
    }

    [HttpGet("out-of-stock")]
    public async Task<IActionResult> GetOutOfStock()
    {
        var inventory = await _inventoryRepository.GetOutOfStockAsync();
        return Ok(inventory);
    }

    [HttpGet("needs-reorder")]
    public async Task<IActionResult> GetItemsNeedingReorder()
    {
        var inventory = await _inventoryRepository.GetItemsNeedingReorderAsync();
        return Ok(inventory);
    }

    [HttpGet("total-stock/{productId}")]
    public async Task<IActionResult> GetTotalStock(int productId)
    {
        var totalStock = await _inventoryRepository.GetTotalStockAsync(productId);
        return Ok(new { ProductId = productId, TotalStock = totalStock });
    }

    [HttpGet("available-stock/{productId}/{warehouseId}")]
    public async Task<IActionResult> GetAvailableStock(int productId, int warehouseId)
    {
        var availableStock = await _inventoryRepository.GetAvailableStockAsync(productId, warehouseId);
        return Ok(new { ProductId = productId, WarehouseId = warehouseId, AvailableStock = availableStock });
    }

    [HttpGet("search/{searchTerm}")]
    public async Task<IActionResult> Search(string searchTerm)
    {
        var inventory = await _inventoryRepository.SearchAsync(searchTerm);
        return Ok(inventory);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInventoryItemRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if item already exists for this product-warehouse combination
        var existingItem = await _inventoryRepository.GetByProductAndWarehouseAsync(request.ProductId, request.WarehouseId);
        if (existingItem != null)
            return BadRequest("Inventory item already exists for this product-warehouse combination");

        var inventoryItem = new InventoryItem(
            request.ProductId,
            request.WarehouseId,
            request.Quantity,
            request.ReorderLevel,
            request.ReorderQuantity,
            request.CostPerUnit,
            request.Location,
            request.BinLocation
        );

        var result = await _inventoryRepository.AddAsync(inventoryItem);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateInventoryItemRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        item.UpdateQuantity(request.Quantity);
        item.UpdateReorderLevel(request.ReorderLevel);
        item.UpdateReorderQuantity(request.ReorderQuantity);
        item.UpdateCostPerUnit(request.CostPerUnit);
        item.UpdateLocation(request.Location, request.BinLocation);

        var result = await _inventoryRepository.UpdateAsync(item);
        return Ok(result);
    }

    [HttpPut("{id}/quantity")]
    public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateQuantityRequest request)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        item.UpdateQuantity(request.Quantity);
        var result = await _inventoryRepository.UpdateAsync(item);
        return Ok(result);
    }

    [HttpPut("{id}/reorder-level")]
    public async Task<IActionResult> UpdateReorderLevel(int id, [FromBody] UpdateReorderLevelRequest request)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        item.UpdateReorderLevel(request.ReorderLevel);
        var result = await _inventoryRepository.UpdateAsync(item);
        return Ok(result);
    }

    [HttpPut("{id}/location")]
    public async Task<IActionResult> UpdateLocation(int id, [FromBody] UpdateLocationRequest request)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        item.UpdateLocation(request.Location, request.BinLocation);
        var result = await _inventoryRepository.UpdateAsync(item);
        return Ok(result);
    }

    [HttpPost("{id}/reserve")]
    public async Task<IActionResult> ReserveStock(int id, [FromBody] ReserveStockRequest request)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        try
        {
            item.ReserveStock(request.Quantity);
            var result = await _inventoryRepository.UpdateAsync(item);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/release")]
    public async Task<IActionResult> ReleaseStock(int id, [FromBody] ReleaseStockRequest request)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        try
        {
            item.ReleaseStock(request.Quantity);
            var result = await _inventoryRepository.UpdateAsync(item);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/adjust")]
    public async Task<IActionResult> AdjustStock(int id, [FromBody] AdjustStockRequest request)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        try
        {
            item.AdjustStock(request.Quantity, request.Reason);
            var result = await _inventoryRepository.UpdateAsync(item);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        item.Activate();
        var result = await _inventoryRepository.UpdateAsync(item);
        return Ok(result);
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var item = await _inventoryRepository.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        item.Deactivate();
        var result = await _inventoryRepository.UpdateAsync(item);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _inventoryRepository.DeleteAsync(id);
        return NoContent();
    }
}

public class CreateInventoryItemRequest
{
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public int ReorderQuantity { get; set; }
    public decimal CostPerUnit { get; set; }
    public string Location { get; set; } = string.Empty;
    public string BinLocation { get; set; } = string.Empty;
}

public class UpdateInventoryItemRequest
{
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public int ReorderQuantity { get; set; }
    public decimal CostPerUnit { get; set; }
    public string Location { get; set; } = string.Empty;
    public string BinLocation { get; set; } = string.Empty;
}

public class UpdateQuantityRequest
{
    public int Quantity { get; set; }
}

public class UpdateReorderLevelRequest
{
    public int ReorderLevel { get; set; }
}

public class UpdateLocationRequest
{
    public string Location { get; set; } = string.Empty;
    public string BinLocation { get; set; } = string.Empty;
}

public class ReserveStockRequest
{
    public int Quantity { get; set; }
}

public class ReleaseStockRequest
{
    public int Quantity { get; set; }
}

public class AdjustStockRequest
{
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
}
