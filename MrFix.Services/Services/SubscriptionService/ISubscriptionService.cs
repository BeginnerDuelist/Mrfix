namespace MrFix.Services.Services.SubscriptionService;

using MrFix.Shared.Models.Dto.Subscription;

public interface ISubscriptionService
{
    // Subscription Plans
    Task<List<SubscriptionPlanDto>> GetAllActivePlansAsync(CancellationToken cancellationToken);
    Task<List<SubscriptionPlanDto>> GetAllPlansForAdminAsync(CancellationToken cancellationToken);
    Task<SubscriptionPlanDto?> GetPlanByIdAsync(int planId, CancellationToken cancellationToken);
    Task<(bool success, SubscriptionPlanDto? data, Dictionary<string, string>? errors)> CreateOrUpdatePlanAsync(
        int? planId, SubscriptionPlanDto dto, int? currentUserId, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> DeletePlanAsync(int planId, CancellationToken cancellationToken);

    // User Subscriptions
    Task<UserSubscriptionStatusDto> GetUserSubscriptionStatusAsync(int userId, CancellationToken cancellationToken);
    Task<SubscriptionDto?> GetActiveSubscriptionAsync(int userId, CancellationToken cancellationToken);
    Task<List<SubscriptionDto>> GetSubscriptionHistoryAsync(int userId, CancellationToken cancellationToken);
    Task<(bool success, SubscriptionDto? data, Dictionary<string, string>? errors)> CreateSubscriptionAsync(
        int userId, CreateSubscriptionDto dto, int? currentUserId, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> CancelSubscriptionAsync(
        int userId, int subscriptionId, CancelSubscriptionDto dto, int? currentUserId, CancellationToken cancellationToken);

    // Admin functions
    Task<List<SubscriptionDto>> GetAllActiveSubscriptionsAsync(CancellationToken cancellationToken);
    Task ProcessExpiredSubscriptionsAsync(CancellationToken cancellationToken);
}
