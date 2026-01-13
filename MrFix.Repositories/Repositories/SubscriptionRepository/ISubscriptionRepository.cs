namespace MrFix.Repositories_.Repositories.SubscriptionRepository;

using MrFix.Shared.Models.Tables;
using MrFix.Shared.Enums;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetActiveSubscriptionByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task<Subscription?> GetByIdAsync(int subscriptionId, CancellationToken cancellationToken);
    Task<List<Subscription>> GetUserSubscriptionHistoryAsync(int userId, CancellationToken cancellationToken);
    Task<List<Subscription>> GetAllActiveSubscriptionsAsync(CancellationToken cancellationToken);
    Task<List<Subscription>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken);
    Task<Subscription> CreateAsync(Subscription subscription, int? currentUserId, CancellationToken cancellationToken);
    Task<Subscription?> UpdateAsync(int subscriptionId, Subscription subscription, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> CancelSubscriptionAsync(int subscriptionId, string reason, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> UpdateSubscriptionStatusAsync(int subscriptionId, SubscriptionStatus status, CancellationToken cancellationToken);
}
