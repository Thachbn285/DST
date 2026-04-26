using Microsoft.AspNetCore.Mvc;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierRepository _supplierRepository;

    public SuppliersController(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _supplierRepository.GetAllAsync();
        return Ok(suppliers);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var suppliers = await _supplierRepository.GetActiveAsync();
        return Ok(suppliers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null)
            return NotFound();

        return Ok(supplier);
    }

    [HttpGet("code/{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var supplier = await _supplierRepository.GetByCodeAsync(code);
        if (supplier == null)
            return NotFound();

        return Ok(supplier);
    }

    [HttpGet("search/{searchTerm}")]
    public async Task<IActionResult> Search(string searchTerm)
    {
        var suppliers = await _supplierRepository.SearchAsync(searchTerm);
        return Ok(suppliers);
    }

    [HttpGet("rating/{minRating}")]
    public async Task<IActionResult> GetByRating(decimal minRating)
    {
        var suppliers = await _supplierRepository.GetByRatingAsync(minRating);
        return Ok(suppliers);
    }

    [HttpGet("country/{country}")]
    public async Task<IActionResult> GetByCountry(string country)
    {
        var suppliers = await _supplierRepository.GetByCountryAsync(country);
        return Ok(suppliers);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if code already exists
        if (await _supplierRepository.CodeExistsAsync(request.Code))
            return BadRequest($"Supplier code '{request.Code}' already exists");

        var supplier = new Supplier(
            request.Name,
            request.Code,
            request.ContactPerson,
            request.Email,
            request.PhoneNumber,
            request.Address,
            request.City,
            request.State,
            request.Country,
            request.PostalCode,
            request.Website,
            request.TaxId,
            request.PaymentTerms,
            request.LeadTimeDays
        );

        var result = await _supplierRepository.AddAsync(supplier);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null)
            return NotFound();

        // Check if code conflicts with another supplier
        if (await _supplierRepository.CodeExistsAsync(request.Code, id))
            return BadRequest($"Supplier code '{request.Code}' is already used by another supplier");

        supplier.UpdateDetails(
            request.Name,
            request.ContactPerson,
            request.Email,
            request.PhoneNumber,
            request.Address,
            request.City,
            request.State,
            request.Country,
            request.PostalCode,
            request.Website,
            request.TaxId,
            request.PaymentTerms
        );
        supplier.UpdateLeadTime(request.LeadTimeDays);

        var result = await _supplierRepository.UpdateAsync(supplier);
        return Ok(result);
    }

    [HttpPut("{id}/rating")]
    public async Task<IActionResult> UpdateRating(int id, [FromBody] UpdateRatingRequest request)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null)
            return NotFound();

        supplier.UpdateRating(request.Rating, request.TotalOrders);
        var result = await _supplierRepository.UpdateAsync(supplier);
        return Ok(result);
    }

    [HttpPut("{id}/lead-time")]
    public async Task<IActionResult> UpdateLeadTime(int id, [FromBody] UpdateLeadTimeRequest request)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null)
            return NotFound();

        supplier.UpdateLeadTime(request.LeadTimeDays);
        var result = await _supplierRepository.UpdateAsync(supplier);
        return Ok(result);
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null)
            return NotFound();

        supplier.Activate();
        var result = await _supplierRepository.UpdateAsync(supplier);
        return Ok(result);
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null)
            return NotFound();

        supplier.Deactivate();
        var result = await _supplierRepository.UpdateAsync(supplier);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _supplierRepository.ExistsAsync(id))
            return NotFound();

        await _supplierRepository.DeleteAsync(id);
        return NoContent();
    }
}

public class CreateSupplierRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public int LeadTimeDays { get; set; }
}

public class UpdateSupplierRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public int LeadTimeDays { get; set; }
}

public class UpdateRatingRequest
{
    public decimal Rating { get; set; }
    public int TotalOrders { get; set; }
}

public class UpdateLeadTimeRequest
{
    public int LeadTimeDays { get; set; }
}
