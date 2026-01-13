namespace MrFix.Repositories_.Repositories.PaymentRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class PaymentRepository(ApplicationDbContext dbContext, ICacheService cache) 
    : BaseRepository(cache), IPaymentRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Payment?> GetByIdAsync(int paymentId, CancellationToken cancellationToken)
    {
        return await _dbContext.Payments
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Subscription)
            .FirstOrDefaultAsync(p => p.PaymentId == paymentId, cancellationToken);
    }

    public async Task<Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken)
    {
        return await _dbContext.Payments
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Subscription)
            .FirstOrDefaultAsync(p => p.TransactionId == transactionId, cancellationToken);
    }

    public async Task<List<Payment>> GetUserPaymentsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Payments
            .AsNoTracking()
            .Include(p => p.Subscription)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Payment>> GetPaymentsByStatusAsync(PaymentStatus status, CancellationToken cancellationToken)
    {
        return await _dbContext.Payments
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Subscription)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Payment> CreateAsync(Payment payment, int? currentUserId, CancellationToken cancellationToken)
    {
        payment.CreatedBy = currentUserId;
        payment.CreatedAtUtc = DateTime.UtcNow;
        
        await _dbContext.Payments.AddAsync(payment, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return payment;
    }

    public async Task<bool> UpdateStatusAsync(int paymentId, PaymentStatus status, string? errorMessage, CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments
            .FirstOrDefaultAsync(p => p.PaymentId == paymentId, cancellationToken);

        if (payment == null)
            return false;

        payment.Status = status;
        payment.ErrorMessage = errorMessage;
        payment.UpdatedAtUtc = DateTime.UtcNow;

        if (status == PaymentStatus.Completed)
        {
            payment.CompletedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return true;
    }
}
