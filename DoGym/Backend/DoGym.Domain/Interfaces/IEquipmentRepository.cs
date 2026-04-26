using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IEquipmentRepository
{
    Task<Equipment?> GetByIdAsync(int id);
    Task<Equipment?> GetBySerialNumberAsync(string serialNumber);
    Task<IReadOnlyList<Equipment>> GetAllAsync();
    Task<IReadOnlyList<Equipment>> GetAvailableAsync();
    Task<IReadOnlyList<Equipment>> GetByTypeAsync(EquipmentType equipmentType);
    Task<IReadOnlyList<Equipment>> GetByLocationAsync(string location);
    Task<IReadOnlyList<Equipment>> GetByRoomAsync(string room);
    Task<IReadOnlyList<Equipment>> GetByStatusAsync(EquipmentStatus status);
    Task<IReadOnlyList<Equipment>> GetDueForMaintenanceAsync();
    Task<IReadOnlyList<Equipment>> GetOverdueForMaintenanceAsync();
    Task<IReadOnlyList<Equipment>> GetByBrandAsync(string brand);
    Task<IReadOnlyList<Equipment>> SearchAsync(string searchTerm);
    Task<IReadOnlyList<Equipment>> GetEquipmentPurchasedAfterAsync(DateTime date);
    Task<IReadOnlyList<Equipment>> GetHighUsageEquipmentAsync(int days = 30);
    Task<Equipment> AddAsync(Equipment equipment);
    Task<Equipment> UpdateAsync(Equipment equipment);
    Task<bool> DeleteAsync(int id);
    Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalEquipmentCountAsync();
    Task<int> GetAvailableEquipmentCountAsync();
    Task<decimal> GetTotalEquipmentValueAsync();
    Task<decimal> GetTotalMaintenanceCostAsync();
    Task<int> GetEquipmentNeedingMaintenanceCountAsync();
    Task<IReadOnlyList<Equipment>> GetMostUsedEquipmentAsync(int count = 10);
}
