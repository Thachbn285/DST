using Microsoft.AspNetCore.Mvc;
using DoLibrary.Application.DTOs;
using DoLibrary.Application.Services;

namespace DoLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>> GetAll()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto> GetById(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpGet("isbn/{isbn}")]
    public async Task<ActionResult<BookDto>> GetByISBN(string isbn)
    {
        var book = await _bookService.GetByISBNAsync(isbn);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAvailable()
    {
        var books = await _bookService.GetAvailableBooksAsync();
        return Ok(books);
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetByCategory(string category)
    {
        var books = await _bookService.GetByCategoryAsync(category);
        return Ok(books);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<BookDto>>> Search([FromQuery] string term)
    {
        var books = await _bookService.SearchAsync(term);
        return Ok(books);
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto createBookDto)
    {
        try
        {
            var book = await _bookService.CreateAsync(createBookDto);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BookDto>> Update(Guid id, [FromBody] UpdateBookDto updateBookDto)
    {
        try
        {
            var book = await _bookService.UpdateAsync(id, updateBookDto);
            return Ok(book);
        }
        catch (Application.Exceptions.NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _bookService.DeleteAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
