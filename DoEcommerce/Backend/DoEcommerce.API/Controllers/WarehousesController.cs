using Microsoft.AspNetCore.Mvc;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseRepository _warehouseRepository;

    public WarehousesController(IWarehouseRepository warehouseRepository)
    {
        _warehouseRepository = warehouseRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var warehouses = await _warehouseRepository.GetAllAsync();
        return Ok(warehouses);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var warehouses = await _warehouseRepository.GetActiveAsync();
        return Ok(warehouses);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null)
            return NotFound();

        return Ok(warehouse);
    }

    [HttpGet("code/{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var warehouse = await _warehouseRepository.GetByCodeAsync(code);
        if (warehouse == null)
            return NotFound();

        return Ok(warehouse);
    }

    [HttpGet("search/{searchTerm}")]
    public async Task<IActionResult> Search(string searchTerm)
    {
        var warehouses = await _warehouseRepository.SearchAsync(searchTerm);
        return Ok(warehouses);
    }

    [HttpGet("city/{city}")]
    public async Task<IActionResult> GetByCity(string city)
    {
        var warehouses = await _warehouseRepository.GetByCityAsync(city);
        return Ok(warehouses);
    }

    [HttpGet("country/{country}")]
    public async Task<IActionResult> GetByCountry(string country)
    {
        var warehouses = await _warehouseRepository.GetByCountryAsync(country);
        return Ok(warehouses);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if code already exists
        if (await _warehouseRepository.CodeExistsAsync(request.Code))
            return BadRequest($"Warehouse code '{request.Code}' already exists");

        var warehouse = new Warehouse(
            request.Name,
            request.Code,
            request.Address,
            request.City,
            request.State,
            request.Country,
            request.PostalCode,
            request.PhoneNumber,
            request.Email,
            request.StorageCapacity
        );

        var result = await _warehouseRepository.AddAsync(warehouse);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateWarehouseRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null)
            return NotFound();

        // Check if code conflicts with another warehouse
        if (await _warehouseRepository.CodeExistsAsync(request.Code, id))
            return BadRequest($"Warehouse code '{request.Code}' is already used by another warehouse");

        warehouse.UpdateDetails(
            request.Name,
            request.Address,
            request.City,
            request.State,
            request.Country,
            request.PostalCode,
            request.PhoneNumber,
            request.Email
        );
        warehouse.UpdateCapacity(request.StorageCapacity);

        var result = await _warehouseRepository.UpdateAsync(warehouse);
        return Ok(result);
    }

    [HttpPut("{id}/capacity")]
    public async Task<IActionResult> UpdateCapacity(int id, [FromBody] UpdateCapacityRequest request)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null)
            return NotFound();

        warehouse.UpdateCapacity(request.StorageCapacity);
        var result = await _warehouseRepository.UpdateAsync(warehouse);
        return Ok(result);
    }

    [HttpPut("{id}/utilization")]
    public async Task<IActionResult> UpdateUtilization(int id, [FromBody] UpdateUtilizationRequest request)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null)
            return NotFound();

        warehouse.UpdateUtilization(request.CurrentUtilization);
        var result = await _warehouseRepository.UpdateAsync(warehouse);
        return Ok(result);
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null)
            return NotFound();

        warehouse.Activate();
        var result = await _warehouseRepository.UpdateAsync(warehouse);
        return Ok(result);
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null)
            return NotFound();

        warehouse.Deactivate();
        var result = await _warehouseRepository.UpdateAsync(warehouse);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _warehouseRepository.ExistsAsync(id))
            return NotFound();

        await _warehouseRepository.DeleteAsync(id);
        return NoContent();
    }
}

public class CreateWarehouseRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal StorageCapacity { get; set; }
}

public class UpdateWarehouseRequest
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal StorageCapacity { get; set; }
}

public class UpdateCapacityRequest
{
    public decimal StorageCapacity { get; set; }
}

public class UpdateUtilizationRequest
{
    public decimal CurrentUtilization { get; set; }
}
