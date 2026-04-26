using DoLibrary.Domain.Interfaces;
using DoLibrary.Infrastructure.Data;
using DoLibrary.Infrastructure.Repositories;

namespace DoLibrary.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _context;
    private IBookRepository? _books;
    private IMemberRepository? _members;
    private IBorrowingRepository? _borrowings;

    public UnitOfWork(LibraryDbContext context)
    {
        _context = context;
    }

    public IBookRepository Books => _books ??= new BookRepository(_context);
    public IMemberRepository Members => _members ??= new MemberRepository(_context);
    public IBorrowingRepository Borrowings => _borrowings ??= new BorrowingRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
