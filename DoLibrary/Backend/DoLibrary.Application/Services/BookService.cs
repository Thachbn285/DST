namespace DoLibrary.Application.Services;

public class BookService : IBookService
{
    private readonly IUnitOfWork _unitOfWork;

    public BookService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BookDto?> GetByIdAsync(Guid id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);
        return book != null ? MapToDto(book) : null;
    }

    public async Task<BookDto?> GetByISBNAsync(string isbn)
    {
        var book = await _unitOfWork.Books.GetByISBNAsync(isbn);
        return book != null ? MapToDto(book) : null;
    }

    public async Task<IEnumerable<BookDto>> GetAllAsync()
    {
        var books = await _unitOfWork.Books.GetAllAsync();
        return books.Select(MapToDto);
    }

    public async Task<IEnumerable<BookDto>> GetAvailableBooksAsync()
    {
        var books = await _unitOfWork.Books.GetAvailableBooksAsync();
        return books.Select(MapToDto);
    }

    public async Task<IEnumerable<BookDto>> GetByCategoryAsync(string category)
    {
        var books = await _unitOfWork.Books.GetByCategoryAsync(category);
        return books.Select(MapToDto);
    }

    public async Task<IEnumerable<BookDto>> SearchAsync(string searchTerm)
    {
        var books = await _unitOfWork.Books.SearchAsync(searchTerm);
        return books.Select(MapToDto);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto createBookDto)
    {
        if (await _unitOfWork.Books.ExistsByISBNAsync(createBookDto.ISBN))
            throw new InvalidOperationException($"Book with ISBN {createBookDto.ISBN} already exists");

        var book = new Book(
            createBookDto.Title,
            createBookDto.Author,
            createBookDto.ISBN,
            createBookDto.Description,
            createBookDto.PublishedDate,
            createBookDto.TotalCopies,
            createBookDto.Category);

        await _unitOfWork.Books.AddAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(book);
    }

    public async Task<BookDto> UpdateAsync(Guid id, UpdateBookDto updateBookDto)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);
        if (book == null)
            throw new NotFoundException($"Book with ID {id} not found");

        book.UpdateDetails(
            updateBookDto.Title,
            updateBookDto.Author,
            updateBookDto.Description,
            updateBookDto.Category);
        
        book.UpdateTotalCopies(updateBookDto.TotalCopies);

        await _unitOfWork.Books.UpdateAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(book);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);
        if (book == null)
            return false;

        await _unitOfWork.Books.DeleteAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            Description = book.Description,
            PublishedDate = book.PublishedDate,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            Category = book.Category,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }
}
