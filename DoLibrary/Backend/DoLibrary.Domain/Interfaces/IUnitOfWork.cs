namespace DoLibrary.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }
    IMemberRepository Members { get; }
    IBorrowingRepository Borrowings { get; }
    
    Task<int> SaveChangesAsync();
}
