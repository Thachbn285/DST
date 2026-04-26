namespace DoLibrary.Application.Services;

public interface IBorrowingService
{
    Task<BorrowingDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<BorrowingDto>> GetAllAsync();
    Task<IEnumerable<BorrowingDto>> GetActiveBorrowingsAsync();
    Task<IEnumerable<BorrowingDto>> GetOverdueBorrowingsAsync();
    Task<IEnumerable<BorrowingDto>> GetBorrowingsByMemberAsync(Guid memberId);
    Task<BorrowingDto> BorrowBookAsync(CreateBorrowingDto createBorrowingDto);
    Task<BorrowingDto> ReturnBookAsync(Guid id, ReturnBookDto returnBookDto);
}
