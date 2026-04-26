namespace DoLibrary.Application.Services;

public interface IBookService
{
    Task<BookDto?> GetByIdAsync(Guid id);
    Task<BookDto?> GetByISBNAsync(string isbn);
    Task<IEnumerable<BookDto>> GetAllAsync();
    Task<IEnumerable<BookDto>> GetAvailableBooksAsync();
    Task<IEnumerable<BookDto>> GetByCategoryAsync(string category);
    Task<IEnumerable<BookDto>> SearchAsync(string searchTerm);
    Task<BookDto> CreateAsync(CreateBookDto createBookDto);
    Task<BookDto> UpdateAsync(Guid id, UpdateBookDto updateBookDto);
    Task<bool> DeleteAsync(Guid id);
}
