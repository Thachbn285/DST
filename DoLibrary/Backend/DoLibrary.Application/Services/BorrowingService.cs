namespace DoLibrary.Application.Services;

public class BorrowingService : IBorrowingService
{
    private readonly IUnitOfWork _unitOfWork;

    public BorrowingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BorrowingDto?> GetByIdAsync(Guid id)
    {
        var borrowing = await _unitOfWork.Borrowings.GetByIdAsync(id);
        return borrowing != null ? MapToDto(borrowing) : null;
    }

    public async Task<IEnumerable<BorrowingDto>> GetAllAsync()
    {
        var borrowings = await _unitOfWork.Borrowings.GetAllAsync();
        return borrowings.Select(MapToDto);
    }

    public async Task<IEnumerable<BorrowingDto>> GetActiveBorrowingsAsync()
    {
        var borrowings = await _unitOfWork.Borrowings.GetActiveBorrowingsAsync();
        return borrowings.Select(MapToDto);
    }

    public async Task<IEnumerable<BorrowingDto>> GetOverdueBorrowingsAsync()
    {
        var borrowings = await _unitOfWork.Borrowings.GetOverdueBorrowingsAsync();
        return borrowings.Select(MapToDto);
    }

    public async Task<IEnumerable<BorrowingDto>> GetBorrowingsByMemberAsync(Guid memberId)
    {
        var borrowings = await _unitOfWork.Borrowings.GetBorrowingsByMemberAsync(memberId);
        return borrowings.Select(MapToDto);
    }

    public async Task<BorrowingDto> BorrowBookAsync(CreateBorrowingDto createBorrowingDto)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(createBorrowingDto.BookId);
        if (book == null)
            throw new NotFoundException($"Book with ID {createBorrowingDto.BookId} not found");

        var member = await _unitOfWork.Members.GetByIdAsync(createBorrowingDto.MemberId);
        if (member == null)
            throw new NotFoundException($"Member with ID {createBorrowingDto.MemberId} not found");

        if (!book.CanBorrow())
            throw new InvalidOperationException("No copies available for borrowing");

        if (!member.CanBorrow())
            throw new InvalidOperationException("Member cannot borrow more books");

        var borrowing = new Borrowing(
            createBorrowingDto.BookId,
            createBorrowingDto.MemberId,
            DateTime.UtcNow,
            createBorrowingDto.DueDate);

        book.BorrowBook();
        book.AddBorrowing(borrowing);
        member.AddBorrowing(borrowing);

        await _unitOfWork.Borrowings.AddAsync(borrowing);
        await _unitOfWork.Books.UpdateAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(borrowing);
    }

    public async Task<BorrowingDto> ReturnBookAsync(Guid id, ReturnBookDto returnBookDto)
    {
        var borrowing = await _unitOfWork.Borrowings.GetByIdAsync(id);
        if (borrowing == null)
            throw new NotFoundException($"Borrowing with ID {id} not found");

        if (borrowing.IsReturned)
            throw new InvalidOperationException("Book has already been returned");

        var book = await _unitOfWork.Books.GetByIdAsync(borrowing.BookId);
        if (book != null)
        {
            book.ReturnBook();
            await _unitOfWork.Books.UpdateAsync(book);
        }

        borrowing.ReturnBook(returnBookDto.ReturnDate);
        await _unitOfWork.Borrowings.UpdateAsync(borrowing);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(borrowing);
    }

    private static BorrowingDto MapToDto(Borrowing borrowing)
    {
        return new BorrowingDto
        {
            Id = borrowing.Id,
            BookId = borrowing.BookId,
            MemberId = borrowing.MemberId,
            BorrowDate = borrowing.BorrowDate,
            DueDate = borrowing.DueDate,
            ReturnDate = borrowing.ReturnDate,
            IsReturned = borrowing.IsReturned,
            LateFee = borrowing.LateFee,
            CreatedAt = borrowing.CreatedAt,
            UpdatedAt = borrowing.UpdatedAt
        };
    }
}
