namespace MrFix.Repositories_.Repositories.PaymentRepository;

using MrFix.Shared.Models.Tables;
using MrFix.Shared.Enums;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int paymentId, CancellationToken cancellationToken);
    Task<Payment?> GetByTransactionIdAsync(string transactionId, CancellationToken cancellationToken);
    Task<List<Payment>> GetUserPaymentsAsync(int userId, CancellationToken cancellationToken);
    Task<List<Payment>> GetPaymentsByStatusAsync(PaymentStatus status, CancellationToken cancellationToken);
    Task<Payment> CreateAsync(Payment payment, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> UpdateStatusAsync(int paymentId, PaymentStatus status, string? errorMessage, CancellationToken cancellationToken);
}
