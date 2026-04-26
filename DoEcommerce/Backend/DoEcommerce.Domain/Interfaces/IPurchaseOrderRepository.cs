using DoEcommerce.Domain.Entities;

namespace DoEcommerce.Domain.Interfaces;

public interface IPurchaseOrderRepository
{
    Task<PurchaseOrder?> GetByIdAsync(int id);
    Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber);
    Task<IReadOnlyList<PurchaseOrder>> GetAllAsync();
    Task<IReadOnlyList<PurchaseOrder>> GetBySupplierAsync(int supplierId);
    Task<IReadOnlyList<PurchaseOrder>> GetByStatusAsync(string status);
    Task<IReadOnlyList<PurchaseOrder>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<PurchaseOrder>> GetPendingAsync();
    Task<IReadOnlyList<PurchaseOrder>> GetApprovedAsync();
    Task<IReadOnlyList<PurchaseOrder>> GetShippedAsync();
    Task<IReadOnlyList<PurchaseOrder>> GetDeliveredAsync();
    Task<PurchaseOrder> AddAsync(PurchaseOrder purchaseOrder);
    Task<PurchaseOrder> UpdateAsync(PurchaseOrder purchaseOrder);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> OrderNumberExistsAsync(string orderNumber, int? excludeId = null);
}
