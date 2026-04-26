using Microsoft.AspNetCore.Mvc;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Entities;

namespace DoEcommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ICouponRepository _couponRepository;

    public CouponsController(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var coupons = await _couponRepository.GetAllAsync();
        return Ok(coupons);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var coupons = await _couponRepository.GetActiveAsync();
        return Ok(coupons);
    }

    [HttpGet("valid")]
    public async Task<IActionResult> GetValid()
    {
        var coupons = await _couponRepository.GetValidAsync();
        return Ok(coupons);
    }

    [HttpGet("expired")]
    public async Task<IActionResult> GetExpired()
    {
        var coupons = await _couponRepository.GetExpiredAsync();
        return Ok(coupons);
    }

    [HttpGet("usage-limit-reached")]
    public async Task<IActionResult> GetUsageLimitReached()
    {
        var coupons = await _couponRepository.GetByUsageLimitAsync();
        return Ok(coupons);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        return Ok(coupon);
    }

    [HttpGet("code/{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var coupon = await _couponRepository.GetByCodeAsync(code);
        if (coupon == null)
            return NotFound();

        return Ok(coupon);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCouponRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if code already exists
        if (await _couponRepository.CodeExistsAsync(request.Code))
            return BadRequest($"Coupon code '{request.Code}' already exists");

        var coupon = new Coupon(
            request.Code,
            request.Name,
            request.Description,
            request.DiscountType,
            request.DiscountValue,
            request.MinimumOrderAmount,
            request.StartDate,
            request.EndDate,
            request.UsageLimit,
            request.UsageLimitPerCustomer,
            request.MaximumDiscountAmount
        );

        // Set additional properties
        if (request.ApplicableProductIds != null)
            coupon.UpdateApplicableProducts(request.ApplicableProductIds, request.ApplicableCategoryIds, 
                request.ExcludedProductIds, request.ExcludedCategoryIds);

        if (request.FreeShipping)
            coupon.EnableFreeShipping();

        if (request.FirstTimeCustomerOnly)
            coupon.SetFirstTimeCustomerOnly(true);

        if (!request.IsPublic)
            coupon.MakePrivate();

        var result = await _couponRepository.AddAsync(coupon);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCouponRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        // Check if code conflicts with another coupon
        if (await _couponRepository.CodeExistsAsync(request.Code, id))
            return BadRequest($"Coupon code '{request.Code}' is already used by another coupon");

        coupon.UpdateDetails(
            request.Name,
            request.Description,
            request.DiscountValue,
            request.MinimumOrderAmount,
            request.MaximumDiscountAmount
        );

        coupon.UpdateDates(request.StartDate, request.EndDate);
        coupon.UpdateUsageLimits(request.UsageLimit, request.UsageLimitPerCustomer);

        if (request.ApplicableProductIds != null)
            coupon.UpdateApplicableProducts(request.ApplicableProductIds, request.ApplicableCategoryIds, 
                request.ExcludedProductIds, request.ExcludedCategoryIds);

        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.Activate();
        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.Deactivate();
        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("{id}/make-public")]
    public async Task<IActionResult> MakePublic(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.MakePublic();
        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("{id}/make-private")]
    public async Task<IActionResult> MakePrivate(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.MakePrivate();
        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("{id}/enable-free-shipping")]
    public async Task<IActionResult> EnableFreeShipping(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.EnableFreeShipping();
        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("{id}/disable-free-shipping")]
    public async Task<IActionResult> DisableFreeShipping(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.DisableFreeShipping();
        var result = await _couponRepository.UpdateAsync(coupon);
        return Ok(result);
    }

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponRequest request)
    {
        var coupon = await _couponRepository.GetByCodeAsync(request.Code);
        if (coupon == null)
            return NotFound("Coupon not found");

        var isValid = coupon.IsValid(request.OrderAmount, request.CustomerId, request.ProductIds, request.CategoryIds);
        var discount = isValid ? coupon.CalculateDiscount(request.OrderAmount, request.CustomerId, request.ProductIds, request.CategoryIds) : 0;

        return Ok(new
        {
            IsValid = isValid,
            Discount = discount,
            Coupon = new
            {
                Id = coupon.Id,
                Code = coupon.Code,
                Name = coupon.Name,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MinimumOrderAmount = coupon.MinimumOrderAmount,
                FreeShipping = coupon.FreeShipping,
                IsExpired = coupon.IsExpired,
                UsagePercentage = coupon.UsagePercentage
            }
        });
    }

    [HttpPost("{id}/use")]
    public async Task<IActionResult> UseCoupon(int id, [FromBody] UseCouponRequest request)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
            return NotFound();

        try
        {
            coupon.UseCoupon(request.CustomerId, request.OrderId);
            var result = await _couponRepository.UpdateAsync(coupon);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _couponRepository.ExistsAsync(id))
            return NotFound();

        await _couponRepository.DeleteAsync(id);
        return NoContent();
    }
}

public class CreateCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    public decimal MaximumDiscountAmount { get; set; } = decimal.MaxValue;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int UsageLimit { get; set; } = 0;
    public int UsageLimitPerCustomer { get; set; } = 1;
    public string? ApplicableProductIds { get; set; }
    public string? ApplicableCategoryIds { get; set; }
    public string? ExcludedProductIds { get; set; }
    public string? ExcludedCategoryIds { get; set; }
    public bool FreeShipping { get; set; } = false;
    public bool FirstTimeCustomerOnly { get; set; } = false;
    public bool IsPublic { get; set; } = true;
}

public class UpdateCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    public decimal MaximumDiscountAmount { get; set; } = decimal.MaxValue;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int UsageLimit { get; set; } = 0;
    public int UsageLimitPerCustomer { get; set; } = 1;
    public string? ApplicableProductIds { get; set; }
    public string? ApplicableCategoryIds { get; set; }
    public string? ExcludedProductIds { get; set; }
    public string? ExcludedCategoryIds { get; set; }
}

public class ValidateCouponRequest
{
    public string Code { get; set; } = string.Empty;
    public decimal OrderAmount { get; set; }
    public int CustomerId { get; set; }
    public List<int> ProductIds { get; set; } = new();
    public List<int> CategoryIds { get; set; } = new();
}

public class UseCouponRequest
{
    public int CustomerId { get; set; }
    public int OrderId { get; set; }
}
