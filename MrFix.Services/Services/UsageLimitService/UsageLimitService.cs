namespace MrFix.Services.Services.UsageLimitService;

using MrFix.Repositories_.Repositories.SubscriptionPlanRepository;
using MrFix.Repositories_.Repositories.UsageLimitRepository;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class UsageLimitService : IUsageLimitService
{
    private readonly IUsageLimitRepository _usageLimitRepo;
    private readonly ISubscriptionPlanRepository _subscriptionPlanRepo;

    public UsageLimitService(
        IUsageLimitRepository usageLimitRepo,
        ISubscriptionPlanRepository subscriptionPlanRepo)
    {
        _usageLimitRepo = usageLimitRepo;
        _subscriptionPlanRepo = subscriptionPlanRepo;
    }

    public async Task<(bool canPerform, string? errorMessage)> CanPerformActionAsync(
        int userId, UsageLimitType limitType, CancellationToken cancellationToken)
    {
        var limit = await _usageLimitRepo.GetUserLimitAsync(userId, limitType, cancellationToken);

        if (limit == null)
        {
            // No limit set = unlimited access
            return (true, null);
        }

        // Check if limit needs reset
        if (limit.ResetDate < DateTime.UtcNow)
        {
            await _usageLimitRepo.ResetUsageAsync(userId, limitType, cancellationToken);
            return (true, null);
        }

        if (limit.CurrentUsage >= limit.LimitValue)
        {
            var message = limitType switch
            {
                UsageLimitType.JobRequestsPerMonth => $"Ați atins limita de {limit.LimitValue} cereri pe lună. Upgrade la plan Premium pentru cereri nelimitate.",
                UsageLimitType.QuotesPerMonth => $"Ați atins limita de {limit.LimitValue} oferte pe lună. Upgrade la plan Professional pentru oferte nelimitate.",
                _ => "Ați atins limita pentru această acțiune. Contactați suportul pentru mai multe detalii."
            };
            
            return (false, message);
        }

        return (true, null);
    }

    public async Task<bool> IncrementUsageAsync(
        int userId, UsageLimitType limitType, CancellationToken cancellationToken)
    {
        return await _usageLimitRepo.IncrementUsageAsync(userId, limitType, cancellationToken);
    }

    public async Task ResetExpiredLimitsAsync(CancellationToken cancellationToken)
    {
        var expiredLimits = await _usageLimitRepo.GetExpiredLimitsAsync(cancellationToken);

        foreach (var limit in expiredLimits)
        {
            await _usageLimitRepo.ResetUsageAsync(limit.UserId, limit.LimitType, cancellationToken);
        }
    }

    public async Task InitializeDefaultLimitsForNewUserAsync(
        int userId, bool isProfessional, int? currentUserId, CancellationToken cancellationToken)
    {
        var defaultPlan = await _subscriptionPlanRepo.GetDefaultPlanForUserTypeAsync(isProfessional, cancellationToken);

        if (defaultPlan == null)
            return;

        var now = DateTime.UtcNow;
        var resetDate = now.AddDays(30);

        if (isProfessional && defaultPlan.QuotesLimit.HasValue)
        {
            var limit = new UsageLimit
            {
                UserId = userId,
                LimitType = UsageLimitType.QuotesPerMonth,
                CurrentUsage = 0,
                LimitValue = defaultPlan.QuotesLimit.Value,
                ResetDate = resetDate,
                ResetPeriodDays = 30
            };
            await _usageLimitRepo.CreateOrUpdateAsync(limit, currentUserId, cancellationToken);
        }
        else if (!isProfessional && defaultPlan.JobRequestsLimit.HasValue)
        {
            var limit = new UsageLimit
            {
                UserId = userId,
                LimitType = UsageLimitType.JobRequestsPerMonth,
                CurrentUsage = 0,
                LimitValue = defaultPlan.JobRequestsLimit.Value,
                ResetDate = resetDate,
                ResetPeriodDays = 30
            };
            await _usageLimitRepo.CreateOrUpdateAsync(limit, currentUserId, cancellationToken);
        }
    }
}
