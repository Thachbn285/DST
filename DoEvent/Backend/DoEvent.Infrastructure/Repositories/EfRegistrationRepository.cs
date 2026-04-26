using DoEvent.Domain.Entities;
using DoEvent.Domain.Interfaces;
using DoEvent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoEvent.Infrastructure.Repositories;

public class EfRegistrationRepository : IRegistrationRepository
{
    private readonly DoEventDbContext _context;

    public EfRegistrationRepository(DoEventDbContext context)
    {
        _context = context;
    }

    public async Task<Registration?> GetByIdAsync(int id)
    {
        return await _context.Registrations
            .Include(r => r.Event)
            .Include(r => r.Attendee)
            .Include(r => r.Ticket)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IReadOnlyList<Registration>> GetByEventAsync(int eventId)
    {
        return await _context.Registrations
            .Where(r => r.EventId == eventId)
            .Include(r => r.Attendee)
            .Include(r => r.Ticket)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Registration>> GetByAttendeeAsync(int attendeeId)
    {
        return await _context.Registrations
            .Where(r => r.AttendeeId == attendeeId)
            .Include(r => r.Event)
            .Include(r => r.Ticket)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Registration>> GetByStatusAsync(RegistrationStatus status)
    {
        return await _context.Registrations
            .Where(r => r.Status == status)
            .Include(r => r.Event)
            .Include(r => r.Attendee)
            .ToListAsync();
    }

    public async Task<Registration?> GetByQrCodeAsync(string qrCode)
    {
        return await _context.Registrations
            .Include(r => r.Event)
            .Include(r => r.Attendee)
            .FirstOrDefaultAsync(r => r.QrCode == qrCode);
    }

    public async Task<Registration> AddAsync(Registration registration)
    {
        await _context.Registrations.AddAsync(registration);
        await _context.SaveChangesAsync();
        return registration;
    }

    public async Task<Registration> UpdateAsync(Registration registration)
    {
        _context.Registrations.Update(registration);
        await _context.SaveChangesAsync();
        return registration;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var registration = await _context.Registrations.FindAsync(id);
        if (registration == null) return false;

        _context.Registrations.Remove(registration);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetRegistrationCountByEventAsync(int eventId)
    {
        return await _context.Registrations.CountAsync(r => r.EventId == eventId && r.Status != RegistrationStatus.Cancelled);
    }

    public async Task<decimal> GetTotalRevenueByEventAsync(int eventId)
    {
        return await _context.Registrations
            .Where(r => r.EventId == eventId && r.Status == RegistrationStatus.Confirmed)
            .SumAsync(r => r.AmountPaid);
    }
}
