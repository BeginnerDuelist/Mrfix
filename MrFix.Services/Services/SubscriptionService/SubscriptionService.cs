namespace MrFix.Services.Services.SubscriptionService;

using MrFix.Repositories_.Repositories.SubscriptionPlanRepository;
using MrFix.Repositories_.Repositories.SubscriptionRepository;
using MrFix.Repositories_.Repositories.UsageLimitRepository;
using MrFix.Repositories_.Repositories.UserRepository;
using MrFix.Shared.Enums;
using MrFix.Shared.Exceptions;
using MrFix.Shared.Models.Dto.Subscription;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ISubscriptionPlanRepository _subscriptionPlanRepo;
    private readonly ISubscriptionRepository _subscriptionRepo;
    private readonly IUsageLimitRepository _usageLimitRepo;
    private readonly IUserRepository _userRepo;
    private readonly ICacheService _cacheService;

    // Cache keys
    private const string CacheKeyPrefix = "SubscriptionService_";
    private const string CacheKeyActivePlans = CacheKeyPrefix + "ActivePlans";
    private const string CacheKeyAllPlans = CacheKeyPrefix + "AllPlans";
    private const string CacheKeyPlanById = CacheKeyPrefix + "Plan_";
    private const string CacheKeyUserStatus = CacheKeyPrefix + "UserStatus_";
    private const string CacheKeyUserSubscription = CacheKeyPrefix + "UserSubscription_";
    private const string CacheKeyUserHistory = CacheKeyPrefix + "UserHistory_";
    private const string CacheKeyAllSubscriptions = CacheKeyPrefix + "AllSubscriptions";

    // Cache expiration times
    private static readonly TimeSpan PlansCacheExpiration = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan UserDataCacheExpiration = TimeSpan.FromMinutes(5);

    public SubscriptionService(
        ISubscriptionPlanRepository subscriptionPlanRepo,
        ISubscriptionRepository subscriptionRepo,
        IUsageLimitRepository usageLimitRepo,
        IUserRepository userRepo,
        ICacheService cacheService)
    {
        _subscriptionPlanRepo = subscriptionPlanRepo;
        _subscriptionRepo = subscriptionRepo;
        _usageLimitRepo = usageLimitRepo;
        _userRepo = userRepo;
        _cacheService = cacheService;
    }

    #region Subscription Plans

    public async Task<List<SubscriptionPlanDto>> GetAllActivePlansAsync(CancellationToken cancellationToken)
    {
        return await _cacheService.GetOrSetAsync(
            CacheKeyActivePlans,
            async () =>
            {
                var plans = await _subscriptionPlanRepo.GetAllActiveAsync(cancellationToken);
                return plans.Select(MapPlanToDto).ToList();
            },
            PlansCacheExpiration,
            cancellationToken);
    }

    public async Task<List<SubscriptionPlanDto>> GetAllPlansForAdminAsync(CancellationToken cancellationToken)
    {
        return await _cacheService.GetOrSetAsync(
            CacheKeyAllPlans,
            async () =>
            {
                var plans = await _subscriptionPlanRepo.GetAllForAdminAsync(cancellationToken);
                return plans.Select(MapPlanToDto).ToList();
            },
            PlansCacheExpiration,
            cancellationToken);
    }

    public async Task<SubscriptionPlanDto?> GetPlanByIdAsync(int planId, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CacheKeyPlanById}{planId}";
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async () =>
            {
                var plan = await _subscriptionPlanRepo.GetByIdAsync(planId, cancellationToken);
                return plan != null ? MapPlanToDto(plan) : null;
            },
            PlansCacheExpiration,
            cancellationToken);
    }

    public async Task<(bool success, SubscriptionPlanDto? data, Dictionary<string, string>? errors)> CreateOrUpdatePlanAsync(
        int? planId, SubscriptionPlanDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string>();

        // Validation
        if (string.IsNullOrWhiteSpace(dto.NameRo))
            errors.Add("nameRo", "Numele în română este obligatoriu");
        
        if (string.IsNullOrWhiteSpace(dto.NameRu))
            errors.Add("nameRu", "Numele în rusă este obligatoriu");

        if (dto.Price < 0)
            errors.Add("price", "Prețul nu poate fi negativ");

        // Check if PlanType already exists (only for new plans)
        if (!planId.HasValue)
        {
            var existingPlan = await _subscriptionPlanRepo.GetByPlanTypeAsync(dto.PlanType, cancellationToken);
            if (existingPlan != null)
            {
                errors.Add("planType", $"Un plan cu tipul '{dto.PlanType}' există deja. Alegeți un alt tip sau editați planul existent.");
            }
        }
        else
        {
            // For updates, check if PlanType is being changed and if new type already exists
            var existingPlan = await _subscriptionPlanRepo.GetByIdAsync(planId.Value, cancellationToken);
            if (existingPlan != null && existingPlan.PlanType != dto.PlanType)
            {
                var planWithNewType = await _subscriptionPlanRepo.GetByPlanTypeAsync(dto.PlanType, cancellationToken);
                if (planWithNewType != null)
                {
                    errors.Add("planType", $"Un plan cu tipul '{dto.PlanType}' există deja. Nu puteți schimba tipul planului.");
                }
            }
        }

        if (errors.Any())
            return (false, null, errors);

        var plan = MapDtoToPlan(dto);

        SubscriptionPlan? result;
        try
        {
            if (planId.HasValue)
            {
                result = await _subscriptionPlanRepo.UpdateAsync(planId.Value, plan, currentUserId, cancellationToken);
            }
            else
            {
                result = await _subscriptionPlanRepo.CreateAsync(plan, currentUserId, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            // Catch database constraint violations
            if (ex.Message.Contains("unique") || ex.Message.Contains("duplicate"))
            {
                errors.Add("planType", $"Un plan cu tipul '{dto.PlanType}' există deja în baza de date.");
            }
            else
            {
                errors.Add("general", $"Eroare la salvare: {ex.Message}");
            }
            return (false, null, errors);
        }

        if (result != null)
        {
            // Invalidate cache
            await InvalidatePlanCacheAsync(planId);
            return (true, MapPlanToDto(result), null);
        }
        
        return (false, null, new Dictionary<string, string> { { "general", "Eroare la salvare" } });
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> DeletePlanAsync(int planId, CancellationToken cancellationToken)
    {
        var success = await _subscriptionPlanRepo.DeleteAsync(planId, cancellationToken);
        
        if (success)
        {
            // Invalidate cache
            await InvalidatePlanCacheAsync(planId);
            return (true, null);
        }
        
        return (false, new Dictionary<string, string> { { "general", "Planul nu a fost găsit" } });
    }

    #endregion

    #region User Subscriptions

    public async Task<UserSubscriptionStatusDto> GetUserSubscriptionStatusAsync(int userId, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CacheKeyUserStatus}{userId}";
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async () =>
            {
                var subscription = await _subscriptionRepo.GetActiveSubscriptionByUserIdAsync(userId, cancellationToken);
                var limits = await _usageLimitRepo.GetAllUserLimitsAsync(userId, cancellationToken);

                var status = new UserSubscriptionStatusDto
                {
                    HasActiveSubscription = subscription != null,
                    CurrentSubscription = subscription != null ? MapSubscriptionToDto(subscription) : null,
                    UsageLimits = limits.Select(MapUsageLimitToDto).ToList()
                };

                // Determine capabilities
                if (subscription?.SubscriptionPlan != null)
                {
                    var jobRequestLimit = limits.FirstOrDefault(l => l.LimitType == UsageLimitType.JobRequestsPerMonth);
                    var quotesLimit = limits.FirstOrDefault(l => l.LimitType == UsageLimitType.QuotesPerMonth);

                    status.CanCreateJobRequest = jobRequestLimit == null || jobRequestLimit.CurrentUsage < jobRequestLimit.LimitValue;
                    status.CanCreateQuote = quotesLimit == null || quotesLimit.CurrentUsage < quotesLimit.LimitValue;
                    
                    status.RemainingJobRequests = jobRequestLimit != null 
                        ? Math.Max(0, jobRequestLimit.LimitValue - jobRequestLimit.CurrentUsage) 
                        : null;
                    
                    status.RemainingQuotes = quotesLimit != null 
                        ? Math.Max(0, quotesLimit.LimitValue - quotesLimit.CurrentUsage) 
                        : null;
                }

                return status;
            },
            UserDataCacheExpiration,
            cancellationToken);
    }

    public async Task<SubscriptionDto?> GetActiveSubscriptionAsync(int userId, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CacheKeyUserSubscription}{userId}";
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async () =>
            {
                var subscription = await _subscriptionRepo.GetActiveSubscriptionByUserIdAsync(userId, cancellationToken);
                return subscription != null ? MapSubscriptionToDto(subscription) : null;
            },
            UserDataCacheExpiration,
            cancellationToken);
    }

    public async Task<List<SubscriptionDto>> GetSubscriptionHistoryAsync(int userId, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CacheKeyUserHistory}{userId}";
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async () =>
            {
                var subscriptions = await _subscriptionRepo.GetUserSubscriptionHistoryAsync(userId, cancellationToken);
                return subscriptions.Select(MapSubscriptionToDto).ToList();
            },
            UserDataCacheExpiration,
            cancellationToken);
    }

    public async Task<(bool success, SubscriptionDto? data, Dictionary<string, string>? errors)> CreateSubscriptionAsync(
        int userId, CreateSubscriptionDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string>();

        // Get the plan
        var plan = await _subscriptionPlanRepo.GetByIdAsync(dto.SubscriptionPlanId, cancellationToken);
        if (plan == null)
        {
            errors.Add("subscriptionPlanId", "Planul selectat nu există");
            return (false, null, errors);
        }

        // Check if user already has an active subscription
        var existingSubscription = await _subscriptionRepo.GetActiveSubscriptionByUserIdAsync(userId, cancellationToken);
        if (existingSubscription != null)
        {
            errors.Add("general", "Utilizatorul are deja un abonament activ");
            return (false, null, errors);
        }

        // Create subscription
        var now = DateTime.UtcNow;
        var subscription = new Subscription
        {
            UserId = userId,
            SubscriptionPlanId = plan.SubscriptionPlanId,
            Status = SubscriptionStatus.Active,
            StartDate = now,
            EndDate = dto.IsYearly ? now.AddYears(1) : now.AddMonths(1),
            AutoRenew = true,
            NextBillingDate = dto.IsYearly ? now.AddYears(1) : now.AddMonths(1),
            PricePaid = dto.IsYearly ? (plan.YearlyPrice ?? plan.Price * 12) : plan.Price
        };

        var created = await _subscriptionRepo.CreateAsync(subscription, currentUserId, cancellationToken);

        // Initialize usage limits
        await InitializeUsageLimitsForSubscriptionAsync(userId, plan, currentUserId, cancellationToken);

        // Invalidate user cache
        await InvalidateUserCacheAsync(userId);

        return (true, MapSubscriptionToDto(created), null);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> CancelSubscriptionAsync(
        int userId, int subscriptionId, CancelSubscriptionDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepo.GetByIdAsync(subscriptionId, cancellationToken);
        
        if (subscription == null || subscription.UserId != userId)
        {
            return (false, new Dictionary<string, string> { { "general", "Abonamentul nu a fost găsit" } });
        }

        var success = await _subscriptionRepo.CancelSubscriptionAsync(subscriptionId, dto.Reason, currentUserId, cancellationToken);
        
        if (success)
        {
            // Invalidate user cache
            await InvalidateUserCacheAsync(userId);
            return (true, null);
        }
        
        return (false, new Dictionary<string, string> { { "general", "Eroare la anulare" } });
    }

    #endregion

    #region Admin Functions

    public async Task<List<SubscriptionDto>> GetAllActiveSubscriptionsAsync(CancellationToken cancellationToken)
    {
        return await _cacheService.GetOrSetAsync(
            CacheKeyAllSubscriptions,
            async () =>
            {
                var subscriptions = await _subscriptionRepo.GetAllActiveSubscriptionsAsync(cancellationToken);
                return subscriptions.Select(MapSubscriptionToDto).ToList();
            },
            TimeSpan.FromMinutes(10), // Shorter cache for admin data
            cancellationToken);
    }

    public async Task ProcessExpiredSubscriptionsAsync(CancellationToken cancellationToken)
    {
        var expiredSubscriptions = await _subscriptionRepo.GetExpiredSubscriptionsAsync(cancellationToken);

        foreach (var subscription in expiredSubscriptions)
        {
            if (subscription.AutoRenew)
            {
                // TODO: Process renewal payment
                // For now, just mark as expired
                await _subscriptionRepo.UpdateSubscriptionStatusAsync(
                    subscription.SubscriptionId, 
                    SubscriptionStatus.Expired, 
                    cancellationToken);
            }
            else
            {
                await _subscriptionRepo.UpdateSubscriptionStatusAsync(
                    subscription.SubscriptionId, 
                    SubscriptionStatus.Expired, 
                    cancellationToken);
            }
        }
    }

    #endregion

    #region Cache Management

    /// <summary>
    /// Invalidates all plan-related cache entries
    /// </summary>
    private async Task InvalidatePlanCacheAsync(int? planId = null)
    {
        await _cacheService.RemoveAsync(CacheKeyActivePlans);
        await _cacheService.RemoveAsync(CacheKeyAllPlans);
        
        if (planId.HasValue)
        {
            await _cacheService.RemoveAsync($"{CacheKeyPlanById}{planId.Value}");
        }
        else
        {
            // Remove all plan by ID caches
            await _cacheService.RemoveByPrefixAsync(CacheKeyPlanById);
        }
    }

    /// <summary>
    /// Invalidates all user-related cache entries
    /// </summary>
    private async Task InvalidateUserCacheAsync(int userId)
    {
        await _cacheService.RemoveAsync($"{CacheKeyUserStatus}{userId}");
        await _cacheService.RemoveAsync($"{CacheKeyUserSubscription}{userId}");
        await _cacheService.RemoveAsync($"{CacheKeyUserHistory}{userId}");
        await _cacheService.RemoveAsync(CacheKeyAllSubscriptions);
    }

    #endregion

    #region Helper Methods

    private async Task InitializeUsageLimitsForSubscriptionAsync(
        int userId, SubscriptionPlan plan, int? currentUserId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var resetDate = now.AddDays(30);

        // Job Requests Limit (for clients)
        if (plan.JobRequestsLimit.HasValue)
        {
            var limit = new UsageLimit
            {
                UserId = userId,
                LimitType = UsageLimitType.JobRequestsPerMonth,
                CurrentUsage = 0,
                LimitValue = plan.JobRequestsLimit.Value,
                ResetDate = resetDate,
                ResetPeriodDays = 30
            };
            await _usageLimitRepo.CreateOrUpdateAsync(limit, currentUserId, cancellationToken);
        }

        // Quotes Limit (for professionals)
        if (plan.QuotesLimit.HasValue)
        {
            var limit = new UsageLimit
            {
                UserId = userId,
                LimitType = UsageLimitType.QuotesPerMonth,
                CurrentUsage = 0,
                LimitValue = plan.QuotesLimit.Value,
                ResetDate = resetDate,
                ResetPeriodDays = 30
            };
            await _usageLimitRepo.CreateOrUpdateAsync(limit, currentUserId, cancellationToken);
        }
    }

    private static SubscriptionPlanDto MapPlanToDto(SubscriptionPlan plan)
    {
        return new SubscriptionPlanDto
        {
            SubscriptionPlanId = plan.SubscriptionPlanId,
            PlanType = plan.PlanType,
            NameRo = plan.NameRo,
            NameRu = plan.NameRu,
            DescriptionRo = plan.DescriptionRo,
            DescriptionRu = plan.DescriptionRu,
            Price = plan.Price,
            YearlyPrice = plan.YearlyPrice,
            JobRequestsLimit = plan.JobRequestsLimit,
            QuotesLimit = plan.QuotesLimit,
            CommissionPercentage = plan.CommissionPercentage,
            HasVerifiedBadge = plan.HasVerifiedBadge,
            HasSearchPriority = plan.HasSearchPriority,
            HasAdvancedStats = plan.HasAdvancedStats,
            HasPriorityNotifications = plan.HasPriorityNotifications,
            HasDirectChat = plan.HasDirectChat,
            CanCreateUrgent = plan.CanCreateUrgent,
            HasInsurance = plan.HasInsurance,
            HasPrioritySupport = plan.HasPrioritySupport,
            CanExportData = plan.CanExportData,
            IsActive = plan.IsActive,
            IsDefault = plan.IsDefault,
            SortOrder = plan.SortOrder
        };
    }

    private static SubscriptionPlan MapDtoToPlan(SubscriptionPlanDto dto)
    {
        return new SubscriptionPlan
        {
            PlanType = dto.PlanType,
            NameRo = dto.NameRo,
            NameRu = dto.NameRu,
            DescriptionRo = dto.DescriptionRo,
            DescriptionRu = dto.DescriptionRu,
            Price = dto.Price,
            YearlyPrice = dto.YearlyPrice,
            JobRequestsLimit = dto.JobRequestsLimit,
            QuotesLimit = dto.QuotesLimit,
            CommissionPercentage = dto.CommissionPercentage,
            HasVerifiedBadge = dto.HasVerifiedBadge,
            HasSearchPriority = dto.HasSearchPriority,
            HasAdvancedStats = dto.HasAdvancedStats,
            HasPriorityNotifications = dto.HasPriorityNotifications,
            HasDirectChat = dto.HasDirectChat,
            CanCreateUrgent = dto.CanCreateUrgent,
            HasInsurance = dto.HasInsurance,
            HasPrioritySupport = dto.HasPrioritySupport,
            CanExportData = dto.CanExportData,
            IsActive = dto.IsActive,
            IsDefault = dto.IsDefault,
            SortOrder = dto.SortOrder
        };
    }

    private static SubscriptionDto MapSubscriptionToDto(Subscription subscription)
    {
        return new SubscriptionDto
        {
            SubscriptionId = subscription.SubscriptionId,
            UserId = subscription.UserId,
            Status = subscription.Status,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            AutoRenew = subscription.AutoRenew,
            NextBillingDate = subscription.NextBillingDate,
            PricePaid = subscription.PricePaid,
            Plan = subscription.SubscriptionPlan != null ? MapPlanToDto(subscription.SubscriptionPlan) : null
        };
    }

    private static UsageLimitDto MapUsageLimitToDto(UsageLimit limit)
    {
        return new UsageLimitDto
        {
            UsageLimitId = limit.UsageLimitId,
            LimitType = limit.LimitType,
            CurrentUsage = limit.CurrentUsage,
            LimitValue = limit.LimitValue,
            ResetDate = limit.ResetDate
        };
    }

    #endregion
}
