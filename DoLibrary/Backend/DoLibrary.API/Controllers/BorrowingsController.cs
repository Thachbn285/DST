using Microsoft.AspNetCore.Mvc;
using DoLibrary.Application.DTOs;
using DoLibrary.Application.Services;

namespace DoLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowingsController : ControllerBase
{
    private readonly IBorrowingService _borrowingService;

    public BorrowingsController(IBorrowingService borrowingService)
    {
        _borrowingService = borrowingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetAll()
    {
        var borrowings = await _borrowingService.GetAllAsync();
        return Ok(borrowings);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BorrowingDto>> GetById(Guid id)
    {
        var borrowing = await _borrowingService.GetByIdAsync(id);
        if (borrowing == null)
            return NotFound();

        return Ok(borrowing);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetActive()
    {
        var borrowings = await _borrowingService.GetActiveBorrowingsAsync();
        return Ok(borrowings);
    }

    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetOverdue()
    {
        var borrowings = await _borrowingService.GetOverdueBorrowingsAsync();
        return Ok(borrowings);
    }

    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetByMember(Guid memberId)
    {
        var borrowings = await _borrowingService.GetBorrowingsByMemberAsync(memberId);
        return Ok(borrowings);
    }

    [HttpPost("borrow")]
    public async Task<ActionResult<BorrowingDto>> BorrowBook([FromBody] CreateBorrowingDto createBorrowingDto)
    {
        try
        {
            var borrowing = await _borrowingService.BorrowBookAsync(createBorrowingDto);
            return CreatedAtAction(nameof(GetById), new { id = borrowing.Id }, borrowing);
        }
        catch (Application.Exceptions.NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/return")]
    public async Task<ActionResult<BorrowingDto>> ReturnBook(Guid id, [FromBody] ReturnBookDto returnBookDto)
    {
        try
        {
            var borrowing = await _borrowingService.ReturnBookAsync(id, returnBookDto);
            return Ok(borrowing);
        }
        catch (Application.Exceptions.NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
