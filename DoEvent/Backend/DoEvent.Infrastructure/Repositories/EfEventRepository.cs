using DoEvent.Domain.Entities;
using DoEvent.Domain.Interfaces;
using DoEvent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEvent.Infrastructure.Repositories;

public class EfEventRepository : IEventRepository
{
    private readonly DoEventDbContext _context;

    public EfEventRepository(DoEventDbContext context)
    {
        _context = context;
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .Include(e => e.Organizer)
            .Include(e => e.Tickets)
            .Include(e => e.Speakers)
            .Include(e => e.Sponsors)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IReadOnlyList<Event>> GetAllAsync()
    {
        return await _context.Events
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Event>> GetByCategoryAsync(int categoryId)
    {
        return await _context.Events
            .Where(e => e.CategoryId == categoryId)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Event>> GetByOrganizerAsync(int organizerId)
    {
        return await _context.Events
            .Where(e => e.OrganizerId == organizerId)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Event>> GetUpcomingEventsAsync()
    {
        return await _context.Events
            .Where(e => e.StartDate >= DateTime.UtcNow && e.Status == EventStatus.Published)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .OrderBy(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Event>> GetByStatusAsync(EventStatus status)
    {
        return await _context.Events
            .Where(e => e.Status == status)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Event>> SearchAsync(string keyword)
    {
        return await _context.Events
            .Where(e => e.Name.Contains(keyword) || e.Description.Contains(keyword))
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event> AddAsync(Event ev)
    {
        await _context.Events.AddAsync(ev);
        await _context.SaveChangesAsync();
        return ev;
    }

    public async Task<Event> UpdateAsync(Event ev)
    {
        _context.Events.Update(ev);
        await _context.SaveChangesAsync();
        return ev;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return false;

        _context.Events.Remove(ev);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Events.AnyAsync(e => e.Id == id);
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Events.CountAsync();
    }
}
