using Microsoft.EntityFrameworkCore;
using DoGym.Domain.Entities;
using DoGym.Domain.Interfaces;

namespace DoGym.Infrastructure.Repositories;

public class EfPaymentRepository : IPaymentRepository
{
    private readonly DoGymDbContext _context;

    public EfPaymentRepository(DoGymDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await _context.Payments
            .Include(p => p.Member)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Payment?> GetByTransactionIdAsync(string transactionId)
    {
        return await _context.Payments
            .Include(p => p.Member)
            .FirstOrDefaultAsync(p => p.TransactionId == transactionId);
    }

    public async Task<IReadOnlyList<Payment>> GetAllAsync()
    {
        return await _context.Payments
            .Include(p => p.Member)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetByMemberAsync(int memberId)
    {
        return await _context.Payments
            .Where(p => p.MemberId == memberId)
            .Include(p => p.Member)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetByTypeAsync(PaymentType paymentType)
    {
        return await _context.Payments
            .Where(p => p.PaymentType == paymentType)
            .Include(p => p.Member)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetByStatusAsync(TransactionStatus status)
    {
        return await _context.Payments
            .Where(p => p.Status == status)
            .Include(p => p.Member)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Payments
            .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
            .Include(p => p.Member)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetPendingPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Pending)
            .Include(p => p.Member)
            .OrderBy(p => p.DueDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetOverduePaymentsAsync()
    {
        var today = DateTime.UtcNow;
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Pending && p.DueDate < today)
            .Include(p => p.Member)
            .OrderBy(p => p.DueDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetPaidPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Completed)
            .Include(p => p.Member)
            .OrderByDescending(p => p.PaidDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetFailedPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Failed)
            .Include(p => p.Member)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetRefundedPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Refunded)
            .Include(p => p.Member)
            .OrderByDescending(p => p.RefundDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetUnpaidMembershipPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.PaymentType == PaymentType.Membership && p.Status == TransactionStatus.Pending)
            .Include(p => p.Member)
            .OrderBy(p => p.DueDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetUnpaidClassPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.PaymentType == PaymentType.Class && p.Status == TransactionStatus.Pending)
            .Include(p => p.Member)
            .OrderBy(p => p.DueDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetUnpaidPersonalTrainingPaymentsAsync()
    {
        return await _context.Payments
            .Where(p => p.PaymentType == PaymentType.PersonalTraining && p.Status == TransactionStatus.Pending)
            .Include(p => p.Member)
            .OrderBy(p => p.DueDate)
            .ToListAsync();
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<Payment> UpdateAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment == null) return false;

        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Payments.AnyAsync(p => p.Id == id);
    }

    public async Task<int> GetTotalPaymentsCountAsync()
    {
        return await _context.Payments.CountAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Completed)
            .SumAsync(p => p.Amount);
    }

    public async Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Payments
            .Where(p => p.Status == TransactionStatus.Completed &&
                       p.PaidDate.HasValue &&
                       p.PaidDate.Value >= startDate && 
                       p.PaidDate.Value <= endDate)
            .SumAsync(p => p.Amount);
    }

    public async Task<decimal> GetRevenueByPaymentTypeAsync(PaymentType paymentType)
    {
        return await _context.Payments
            .Where(p => p.PaymentType == paymentType && p.Status == TransactionStatus.Completed)
            .SumAsync(p => p.Amount);
    }

    public async Task<int> GetPendingPaymentsCountAsync()
    {
        return await _context.Payments
            .CountAsync(p => p.Status == TransactionStatus.Pending);
    }

    public async Task<int> GetOverduePaymentsCountAsync()
    {
        var today = DateTime.UtcNow;
        return await _context.Payments
            .CountAsync(p => p.Status == TransactionStatus.Pending && p.DueDate < today);
    }

    public async Task<IReadOnlyList<Payment>> GetRecentPaymentsAsync(int count = 10)
    {
        return await _context.Payments
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .Include(p => p.Member)
            .ToListAsync();
    }
}
