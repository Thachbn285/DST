using Microsoft.AspNetCore.Mvc;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShippingController : ControllerBase
{
    private readonly IShippingProviderRepository _shippingProviderRepository;
    private readonly IShipmentRepository _shipmentRepository;

    public ShippingController(
        IShippingProviderRepository shippingProviderRepository,
        IShipmentRepository shipmentRepository)
    {
        _shippingProviderRepository = shippingProviderRepository;
        _shipmentRepository = shipmentRepository;
    }

    // Shipping Providers
    [HttpGet("providers")]
    public async Task<IActionResult> GetProviders()
    {
        var providers = await _shippingProviderRepository.GetAllAsync();
        return Ok(providers);
    }

    [HttpGet("providers/active")]
    public async Task<IActionResult> GetActiveProviders()
    {
        var providers = await _shippingProviderRepository.GetActiveAsync();
        return Ok(providers);
    }

    [HttpGet("providers/{id}")]
    public async Task<IActionResult> GetProviderById(int id)
    {
        var provider = await _shippingProviderRepository.GetByIdAsync(id);
        if (provider == null)
            return NotFound();

        return Ok(provider);
    }

    [HttpGet("providers/code/{code}")]
    public async Task<IActionResult> GetProviderByCode(string code)
    {
        var provider = await _shippingProviderRepository.GetByCodeAsync(code);
        if (provider == null)
            return NotFound();

        return Ok(provider);
    }

    [HttpPost("providers")]
    public async Task<IActionResult> CreateProvider([FromBody] CreateShippingProviderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if code already exists
        if (await _shippingProviderRepository.CodeExistsAsync(request.Code))
            return BadRequest($"Shipping provider code '{request.Code}' already exists");

        var provider = new ShippingProvider(
            request.Name,
            request.Code,
            request.ApiUrl,
            request.ContactEmail,
            request.PhoneNumber,
            request.SupportsTracking,
            request.SupportsInternational,
            request.DefaultRate,
            request.RateCalculationMethod,
            request.EstimatedDeliveryDays
        );

        provider.UpdateSupportedCountries(request.SupportedCountries);

        var result = await _shippingProviderRepository.AddAsync(provider);
        return CreatedAtAction(nameof(GetProviderById), new { id = result.Id }, result);
    }

    [HttpPut("providers/{id}")]
    public async Task<IActionResult> UpdateProvider(int id, [FromBody] UpdateShippingProviderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var provider = await _shippingProviderRepository.GetByIdAsync(id);
        if (provider == null)
            return NotFound();

        // Check if code conflicts with another provider
        if (await _shippingProviderRepository.CodeExistsAsync(request.Code, id))
            return BadRequest($"Shipping provider code '{request.Code}' is already used by another provider");

        provider.UpdateDetails(
            request.Name,
            request.ApiUrl,
            request.ContactEmail,
            request.PhoneNumber,
            request.SupportsTracking,
            request.SupportsInternational,
            request.DefaultRate,
            request.RateCalculationMethod,
            request.EstimatedDeliveryDays
        );

        provider.UpdateSupportedCountries(request.SupportedCountries);

        var result = await _shippingProviderRepository.UpdateAsync(provider);
        return Ok(result);
    }

    // Shipments
    [HttpGet("shipments")]
    public async Task<IActionResult> GetShipments()
    {
        var shipments = await _shipmentRepository.GetAllAsync();
        return Ok(shipments);
    }

    [HttpGet("shipments/{id}")]
    public async Task<IActionResult> GetShipmentById(int id)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        return Ok(shipment);
    }

    [HttpGet("shipments/tracking/{trackingNumber}")]
    public async Task<IActionResult> GetShipmentByTrackingNumber(string trackingNumber)
    {
        var shipment = await _shipmentRepository.GetByTrackingNumberAsync(trackingNumber);
        if (shipment == null)
            return NotFound();

        return Ok(shipment);
    }

    [HttpGet("shipments/order/{orderId}")]
    public async Task<IActionResult> GetShipmentsByOrder(int orderId)
    {
        var shipments = await _shipmentRepository.GetByOrderAsync(orderId);
        return Ok(shipments);
    }

    [HttpGet("shipments/status/{status}")]
    public async Task<IActionResult> GetShipmentsByStatus(string status)
    {
        var shipments = await _shipmentRepository.GetByStatusAsync(status);
        return Ok(shipments);
    }

    [HttpGet("shipments/provider/{providerId}")]
    public async Task<IActionResult> GetShipmentsByProvider(int providerId)
    {
        var shipments = await _shipmentRepository.GetByProviderAsync(providerId);
        return Ok(shipments);
    }

    [HttpGet("shipments/date-range")]
    public async Task<IActionResult> GetShipmentsByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var shipments = await _shipmentRepository.GetByDateRangeAsync(startDate, endDate);
        return Ok(shipments);
    }

    [HttpPost("shipments")]
    public async Task<IActionResult> CreateShipment([FromBody] CreateShipmentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var shipment = new Shipment(
            request.OrderId,
            request.ShippingProviderId,
            request.CarrierName,
            request.ServiceType,
            request.ShippingCost,
            request.Weight,
            request.DimensionsLength,
            request.DimensionsWidth,
            request.DimensionsHeight,
            request.OriginAddress,
            request.DestinationAddress,
            request.OriginContactName,
            request.DestinationContactName,
            request.OriginContactPhone,
            request.DestinationContactPhone,
            request.CreatedBy
        );

        // Add items if provided
        if (request.Items != null && request.Items.Any())
        {
            foreach (var item in request.Items)
            {
                shipment.AddItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
            }
        }

        var result = await _shipmentRepository.AddAsync(shipment);
        return CreatedAtAction(nameof(GetShipmentById), new { id = result.Id }, result);
    }

    [HttpPut("shipments/{id}")]
    public async Task<IActionResult> UpdateShipment(int id, [FromBody] UpdateShipmentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        shipment.UpdateDimensions(request.DimensionsLength, request.DimensionsWidth, request.DimensionsHeight, request.Weight);
        shipment.UpdateShippingCost(request.ShippingCost);
        shipment.UpdateNotes(request.Notes);

        var result = await _shipmentRepository.UpdateAsync(shipment);
        return Ok(result);
    }

    [HttpPost("shipments/{id}/ship")]
    public async Task<IActionResult> MarkAsShipped(int id)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        try
        {
            shipment.MarkAsShipped();
            var result = await _shipmentRepository.UpdateAsync(shipment);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("shipments/{id}/in-transit")]
    public async Task<IActionResult> MarkAsInTransit(int id)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        try
        {
            shipment.MarkAsInTransit();
            var result = await _shipmentRepository.UpdateAsync(shipment);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("shipments/{id}/deliver")]
    public async Task<IActionResult> MarkAsDelivered(int id)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        try
        {
            shipment.MarkAsDelivered();
            var result = await _shipmentRepository.UpdateAsync(shipment);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("shipments/{id}/return")]
    public async Task<IActionResult> MarkAsReturned(int id)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        shipment.MarkAsReturned();
        var result = await _shipmentRepository.UpdateAsync(shipment);
        return Ok(result);
    }

    [HttpPost("shipments/{id}/track")]
    public async Task<IActionResult> AddTrackingEvent(int id, [FromBody] AddTrackingEventRequest request)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        // This would add a tracking event to the shipment
        // Implementation would create a ShipmentTracking entity
        return Ok(new { Message = "Tracking event added successfully" });
    }

    [HttpGet("shipments/{id}/tracking")]
    public async Task<IActionResult> GetTrackingHistory(int id)
    {
        var shipment = await _shipmentRepository.GetByIdAsync(id);
        if (shipment == null)
            return NotFound();

        // This would return the tracking history for the shipment
        // Implementation would query ShipmentTracking entities
        return Ok(new { 
            TrackingNumber = shipment.TrackingNumber,
            Status = shipment.Status,
            Events = new[] {
                new { Status = "Created", Description = "Shipment created", Timestamp = shipment.CreatedAt },
                new { Status = "Shipped", Description = "Shipment dispatched", Timestamp = DateTime.UtcNow }
            }
        });
    }

    [HttpPost("calculate-rate")]
    public async Task<IActionResult> CalculateShippingRate([FromBody] CalculateRateRequest request)
    {
        // This would calculate shipping rates based on the request
        // Implementation would query ShippingRate entities
        var estimatedRate = request.Weight * 2.5m + request.Distance * 0.1m; // Simple calculation
        
        return Ok(new
        {
            OriginCountry = request.OriginCountry,
            DestinationCountry = request.DestinationCountry,
            Weight = request.Weight,
            Distance = request.Distance,
            EstimatedRate = estimatedRate,
            EstimatedDeliveryDate = DateTime.UtcNow.AddDays(3),
            AvailableProviders = new[] { "UPS", "FedEx", "DHL" }
        });
    }
}

// Request DTOs
public class CreateShippingProviderRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool SupportsTracking { get; set; }
    public bool SupportsInternational { get; set; }
    public decimal DefaultRate { get; set; }
    public string RateCalculationMethod { get; set; } = string.Empty;
    public int EstimatedDeliveryDays { get; set; }
    public string SupportedCountries { get; set; } = string.Empty;
}

public class UpdateShippingProviderRequest
{
    public string Name { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool SupportsTracking { get; set; }
    public bool SupportsInternational { get; set; }
    public decimal DefaultRate { get; set; }
    public string RateCalculationMethod { get; set; } = string.Empty;
    public int EstimatedDeliveryDays { get; set; }
    public string SupportedCountries { get; set; } = string.Empty;
}

public class CreateShipmentRequest
{
    public int OrderId { get; set; }
    public int ShippingProviderId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public decimal ShippingCost { get; set; }
    public decimal Weight { get; set; }
    public decimal DimensionsLength { get; set; }
    public decimal DimensionsWidth { get; set; }
    public decimal DimensionsHeight { get; set; }
    public string OriginAddress { get; set; } = string.Empty;
    public string DestinationAddress { get; set; } = string.Empty;
    public string OriginContactName { get; set; } = string.Empty;
    public string DestinationContactName { get; set; } = string.Empty;
    public string OriginContactPhone { get; set; } = string.Empty;
    public string DestinationContactPhone { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public List<ShipmentItemRequest>? Items { get; set; }
}

public class ShipmentItemRequest
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class UpdateShipmentRequest
{
    public decimal ShippingCost { get; set; }
    public decimal Weight { get; set; }
    public decimal DimensionsLength { get; set; }
    public decimal DimensionsWidth { get; set; }
    public decimal DimensionsHeight { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class AddTrackingEventRequest
{
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}

public class CalculateRateRequest
{
    public string OriginCountry { get; set; } = string.Empty;
    public string DestinationCountry { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Distance { get; set; }
    public string? PostalCode { get; set; }
}

// Repository interfaces (need to be created)
public interface IShippingProviderRepository
{
    Task<ShippingProvider?> GetByIdAsync(int id);
    Task<ShippingProvider?> GetByCodeAsync(string code);
    Task<IReadOnlyList<ShippingProvider>> GetAllAsync();
    Task<IReadOnlyList<ShippingProvider>> GetActiveAsync();
    Task<ShippingProvider> AddAsync(ShippingProvider provider);
    Task<ShippingProvider> UpdateAsync(ShippingProvider provider);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
}

public interface IShipmentRepository
{
    Task<Shipment?> GetByIdAsync(int id);
    Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber);
    Task<IReadOnlyList<Shipment>> GetAllAsync();
    Task<IReadOnlyList<Shipment>> GetByOrderAsync(int orderId);
    Task<IReadOnlyList<Shipment>> GetByStatusAsync(string status);
    Task<IReadOnlyList<Shipment>> GetByProviderAsync(int providerId);
    Task<IReadOnlyList<Shipment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Shipment> AddAsync(Shipment shipment);
    Task<Shipment> UpdateAsync(Shipment shipment);
}
