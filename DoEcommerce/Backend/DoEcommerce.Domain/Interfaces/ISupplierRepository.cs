using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(int id);
    Task<Supplier?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Supplier>> GetAllAsync();
    Task<IReadOnlyList<Supplier>> GetActiveAsync();
    Task<IReadOnlyList<Supplier>> SearchAsync(string searchTerm);
    Task<Supplier> AddAsync(Supplier supplier);
    Task<Supplier> UpdateAsync(Supplier supplier);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<IReadOnlyList<Supplier>> GetByRatingAsync(decimal minRating);
    Task<IReadOnlyList<Supplier>> GetByCountryAsync(string country);
}
