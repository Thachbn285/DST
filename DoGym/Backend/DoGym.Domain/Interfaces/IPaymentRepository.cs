using DoGym.Domain.Entities;

namespace DoGym.Domain.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment?> GetByTransactionIdAsync(string transactionId);
    Task<IReadOnlyList<Payment>> GetAllAsync();
    Task<IReadOnlyList<Payment>> GetByMemberAsync(int memberId);
    Task<IReadOnlyList<Payment>> GetByTypeAsync(PaymentType paymentType);
    Task<IReadOnlyList<Payment>> GetByStatusAsync(TransactionStatus status);
    Task<IReadOnlyList<Payment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IReadOnlyList<Payment>> GetPendingPaymentsAsync();
    Task<IReadOnlyList<Payment>> GetOverduePaymentsAsync();
    Task<IReadOnlyList<Payment>> GetPaidPaymentsAsync();
    Task<IReadOnlyList<Payment>> GetFailedPaymentsAsync();
    Task<IReadOnlyList<Payment>> GetRefundedPaymentsAsync();
    Task<IReadOnlyList<Payment>> GetUnpaidMembershipPaymentsAsync();
    Task<IReadOnlyList<Payment>> GetUnpaidClassPaymentsAsync();
    Task<IReadOnlyList<Payment>> GetUnpaidPersonalTrainingPaymentsAsync();
    Task<Payment> AddAsync(Payment payment);
    Task<Payment> UpdateAsync(Payment payment);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalPaymentsCountAsync();
    Task<decimal> GetTotalRevenueAsync();
    Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetRevenueByPaymentTypeAsync(PaymentType paymentType);
    Task<int> GetPendingPaymentsCountAsync();
    Task<int> GetOverduePaymentsCountAsync();
    Task<IReadOnlyList<Payment>> GetRecentPaymentsAsync(int count = 10);
}
