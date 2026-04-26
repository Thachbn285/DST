using Microsoft.EntityFrameworkCore;
using DoLibrary.Domain.Entities;
using DoLibrary.Domain.Interfaces;
using DoLibrary.Infrastructure.Data;

namespace DoLibrary.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _context.Books
            .Include(b => b.Borrowings)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book?> GetByISBNAsync(string isbn)
    {
        return await _context.Books
            .Include(b => b.Borrowings)
            .FirstOrDefaultAsync(b => b.ISBN == isbn);
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books
            .Include(b => b.Borrowings)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
    {
        return await _context.Books
            .Include(b => b.Borrowings)
            .Where(b => b.AvailableCopies > 0)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetByCategoryAsync(string category)
    {
        return await _context.Books
            .Include(b => b.Borrowings)
            .Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> SearchAsync(string searchTerm)
    {
        return await _context.Books
            .Include(b => b.Borrowings)
            .Where(b => 
                b.Title.Contains(searchTerm) ||
                b.Author.Contains(searchTerm) ||
                b.ISBN.Contains(searchTerm) ||
                b.Description.Contains(searchTerm))
            .ToListAsync();
    }

    public async Task AddAsync(Book book)
    {
        await _context.Books.AddAsync(book);
    }

    public async Task UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Book book)
    {
        _context.Books.Remove(book);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsByISBNAsync(string isbn)
    {
        return await _context.Books.AnyAsync(b => b.ISBN == isbn);
    }
}
