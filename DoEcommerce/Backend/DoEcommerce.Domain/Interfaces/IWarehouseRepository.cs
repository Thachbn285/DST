using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface IWarehouseRepository
{
    Task<Warehouse?> GetByIdAsync(int id);
    Task<Warehouse?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Warehouse>> GetAllAsync();
    Task<IReadOnlyList<Warehouse>> GetActiveAsync();
    Task<IReadOnlyList<Warehouse>> SearchAsync(string searchTerm);
    Task<Warehouse> AddAsync(Warehouse warehouse);
    Task<Warehouse> UpdateAsync(Warehouse warehouse);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<IReadOnlyList<Warehouse>> GetByCityAsync(string city);
    Task<IReadOnlyList<Warehouse>> GetByCountryAsync(string country);
}
