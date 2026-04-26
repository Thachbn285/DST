using Microsoft.EntityFrameworkCore;
using DoLibrary.Domain.Entities;
using DoLibrary.Domain.Interfaces;
using DoLibrary.Infrastructure.Data;

namespace DoLibrary.Infrastructure.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _context;

    public MemberRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Member?> GetByIdAsync(Guid id)
    {
        return await _context.Members
            .Include(m => m.Borrowings)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Member?> GetByEmailAsync(string email)
    {
        return await _context.Members
            .Include(m => m.Borrowings)
            .FirstOrDefaultAsync(m => m.Email == email);
    }

    public async Task<IEnumerable<Member>> GetAllAsync()
    {
        return await _context.Members
            .Include(m => m.Borrowings)
            .ToListAsync();
    }

    public async Task<IEnumerable<Member>> GetActiveMembersAsync()
    {
        return await _context.Members
            .Include(m => m.Borrowings)
            .Where(m => m.IsActive)
            .ToListAsync();
    }

    public async Task AddAsync(Member member)
    {
        await _context.Members.AddAsync(member);
    }

    public async Task UpdateAsync(Member member)
    {
        _context.Members.Update(member);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Member member)
    {
        _context.Members.Remove(member);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Members.AnyAsync(m => m.Email == email);
    }
}
