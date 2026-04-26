using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;

namespace DoGym.Infrastructure.Repositories;

public class EfEquipmentRepository : IEquipmentRepository
{
    private readonly DoGymDbContext _context;

    public EfEquipmentRepository(DoGymDbContext context)
    {
        _context = context;
    }

    public async Task<Equipment?> GetByIdAsync(int id)
    {
        return await _context.Equipment
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Equipment?> GetBySerialNumberAsync(string serialNumber)
    {
        return await _context.Equipment
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .FirstOrDefaultAsync(e => e.SerialNumber == serialNumber);
    }

    public async Task<IReadOnlyList<Equipment>> GetAllAsync()
    {
        return await _context.Equipment
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Location)
            .ThenBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetAvailableAsync()
    {
        return await _context.Equipment
            .Where(e => e.IsAvailable)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Location)
            .ThenBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetByTypeAsync(EquipmentType equipmentType)
    {
        return await _context.Equipment
            .Where(e => e.EquipmentType == equipmentType)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Location)
            .ThenBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetByLocationAsync(string location)
    {
        return await _context.Equipment
            .Where(e => e.Location.Contains(location))
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetByRoomAsync(string room)
    {
        return await _context.Equipment
            .Where(e => e.Room == room)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetByStatusAsync(EquipmentStatus status)
    {
        return await _context.Equipment
            .Where(e => e.Status == status)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Location)
            .ThenBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetDueForMaintenanceAsync()
    {
        var today = DateTime.UtcNow;
        var dueDate = today.AddDays(7); // Equipment due in next 7 days

        return await _context.Equipment
            .Where(e => e.IsAvailable && e.NextMaintenanceDate <= dueDate)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.NextMaintenanceDate)
            .ThenBy(e => e.Location)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetOverdueForMaintenanceAsync()
    {
        var today = DateTime.UtcNow;

        return await _context.Equipment
            .Where(e => e.IsAvailable && e.NextMaintenanceDate < today)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.NextMaintenanceDate)
            .ThenBy(e => e.Location)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetByBrandAsync(string brand)
    {
        return await _context.Equipment
            .Where(e => e.Brand.Contains(brand))
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Location)
            .ThenBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> SearchAsync(string searchTerm)
    {
        return await _context.Equipment
            .Where(e => e.Name.Contains(searchTerm) ||
                       e.Description.Contains(searchTerm) ||
                       e.Brand.Contains(searchTerm) ||
                       e.Model.Contains(searchTerm) ||
                       e.SerialNumber.Contains(searchTerm) ||
                       e.Location.Contains(searchTerm) ||
                       e.Room.Contains(searchTerm))
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderBy(e => e.Location)
            .ThenBy(e => e.Room)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetEquipmentPurchasedAfterAsync(DateTime date)
    {
        return await _context.Equipment
            .Where(e => e.PurchaseDate >= date)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .OrderByDescending(e => e.PurchaseDate)
            .ThenBy(e => e.Location)
            .ThenBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Equipment>> GetHighUsageEquipmentAsync(int days = 30)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);

        return await _context.Equipment
            .Where(e => e.UsageHistory.Any(uh => uh.UsageDate >= cutoffDate))
            .Select(e => new
            {
                Equipment = e,
                TotalUsage = e.UsageHistory.Count(uh => uh.UsageDate >= cutoffDate),
                TotalDuration = e.UsageHistory.Where(uh => uh.UsageDate >= cutoffDate).Sum(uh => uh.DurationMinutes)
            })
            .OrderByDescending(x => x.TotalUsage)
            .Select(x => x.Equipment)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .ToListAsync();
    }

    public async Task<Equipment> AddAsync(Equipment equipment)
    {
        await _context.Equipment.AddAsync(equipment);
        await _context.SaveChangesAsync();
        return equipment;
    }

    public async Task<Equipment> UpdateAsync(Equipment equipment)
    {
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();
        return equipment;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment == null) return false;

        _context.Equipment.Remove(equipment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeId = null)
    {
        var query = _context.Equipment.Where(e => e.SerialNumber == serialNumber);
        if (excludeId.HasValue)
            query = query.Where(e => e.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Equipment.AnyAsync(e => e.Id == id);
    }

    public async Task<int> GetTotalEquipmentCountAsync()
    {
        return await _context.Equipment.CountAsync();
    }

    public async Task<int> GetAvailableEquipmentCountAsync()
    {
        return await _context.Equipment.CountAsync(e => e.IsAvailable);
    }

    public async Task<decimal> GetTotalEquipmentValueAsync()
    {
        return await _context.Equipment.SumAsync(e => e.PurchasePrice);
    }

    public async Task<decimal> GetTotalMaintenanceCostAsync()
    {
        return await _context.MaintenanceRecords.SumAsync(mr => mr.Cost);
    }

    public async Task<int> GetEquipmentNeedingMaintenanceCountAsync()
    {
        var today = DateTime.UtcNow;
        return await _context.Equipment
            .CountAsync(e => e.IsAvailable && e.NextMaintenanceDate <= today);
    }

    public async Task<IReadOnlyList<Equipment>> GetMostUsedEquipmentAsync(int count = 10)
    {
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        return await _context.Equipment
            .Select(e => new
            {
                Equipment = e,
                UsageCount = e.UsageHistory.Count(uh => uh.UsageDate >= thirtyDaysAgo)
            })
            .OrderByDescending(x => x.UsageCount)
            .Take(count)
            .Select(x => x.Equipment)
            .Include(e => e.UsageHistory)
            .Include(e => e.MaintenanceRecords)
            .ToListAsync();
    }
}
