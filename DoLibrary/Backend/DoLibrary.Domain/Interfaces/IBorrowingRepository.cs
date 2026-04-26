namespace DoLibrary.Domain.Interfaces;

public interface IBorrowingRepository
{
    Task<Borrowing?> GetByIdAsync(Guid id);
    Task<IEnumerable<Borrowing>> GetAllAsync();
    Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync();
    Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync();
    Task<IEnumerable<Borrowing>> GetBorrowingsByMemberAsync(Guid memberId);
    Task<IEnumerable<Borrowing>> GetBorrowingsByBookAsync(Guid bookId);
    Task AddAsync(Borrowing borrowing);
    Task UpdateAsync(Borrowing borrowing);
    Task DeleteAsync(Borrowing borrowing);
}
