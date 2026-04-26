using Microsoft.EntityFrameworkCore;
using DoLibrary.Domain.Entities;
using DoLibrary.Domain.Interfaces;
using DoLibrary.Infrastructure.Data;

namespace DoLibrary.Infrastructure.Repositories;

public class BorrowingRepository : IBorrowingRepository
{
    private readonly LibraryDbContext _context;

    public BorrowingRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Borrowing?> GetByIdAsync(Guid id)
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Borrowing>> GetAllAsync()
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync()
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => !b.IsReturned)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => !b.IsReturned && DateTime.UtcNow > b.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetBorrowingsByMemberAsync(Guid memberId)
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.MemberId == memberId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetBorrowingsByBookAsync(Guid bookId)
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.BookId == bookId)
            .ToListAsync();
    }

    public async Task AddAsync(Borrowing borrowing)
    {
        await _context.Borrowings.AddAsync(borrowing);
    }

    public async Task UpdateAsync(Borrowing borrowing)
    {
        _context.Borrowings.Update(borrowing);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Borrowing borrowing)
    {
        _context.Borrowings.Remove(borrowing);
        await Task.CompletedTask;
    }
}
