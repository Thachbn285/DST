using DoEvent.Domain.Entities;
using DoEvent.Domain.Interfaces;
using DoEvent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEvent.Infrastructure.Repositories;

public class EfTicketRepository : ITicketRepository
{
    private readonly DoEventDbContext _context;

    public EfTicketRepository(DoEventDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets.FindAsync(id);
    }

    public async Task<IReadOnlyList<Ticket>> GetByEventAsync(int eventId)
    {
        return await _context.Tickets
            .Where(t => t.EventId == eventId)
            .ToListAsync();
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<Ticket> UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return false;

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return true;
    }
}

public class EfAttendeeRepository : IAttendeeRepository
{
    private readonly DoEventDbContext _context;

    public EfAttendeeRepository(DoEventDbContext context)
    {
        _context = context;
    }

    public async Task<Attendee?> GetByIdAsync(int id)
    {
        return await _context.Attendees.FindAsync(id);
    }

    public async Task<Attendee?> GetByEmailAsync(string email)
    {
        return await _context.Attendees.FirstOrDefaultAsync(a => a.Email == email);
    }

    public async Task<IReadOnlyList<Attendee>> GetAllAsync()
    {
        return await _context.Attendees.ToListAsync();
    }

    public async Task<Attendee> AddAsync(Attendee attendee)
    {
        await _context.Attendees.AddAsync(attendee);
        await _context.SaveChangesAsync();
        return attendee;
    }

    public async Task<Attendee> UpdateAsync(Attendee attendee)
    {
        _context.Attendees.Update(attendee);
        await _context.SaveChangesAsync();
        return attendee;
    }
}
