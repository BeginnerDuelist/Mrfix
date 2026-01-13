namespace MrFix.Repositories_.Repositories.SubscriptionPlanRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class SubscriptionPlanRepository(ApplicationDbContext dbContext, ICacheService cache) 
    : BaseRepository(cache), ISubscriptionPlanRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private const string CacheKey = "SubscriptionPlans_Active";
    private const string CacheKeyAll = "SubscriptionPlans_All";

    public async Task<List<SubscriptionPlan>> GetAllActiveAsync(CancellationToken cancellationToken)
    {
        return await GetCachedOrAddAsync(CacheKey, async () =>
        {
            return await _dbContext.SubscriptionPlans
                .AsNoTracking()
                .Where(sp => sp.IsActive)
                .OrderBy(sp => sp.SortOrder)
                .ToListAsync(cancellationToken);
        });
    }

    public async Task<List<SubscriptionPlan>> GetAllForAdminAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .Include(sp => sp.CreatedByUser)
            .Include(sp => sp.UpdatedByUser)
            .OrderBy(sp => sp.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<SubscriptionPlan?> GetByIdAsync(int planId, CancellationToken cancellationToken)
    {
        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(sp => sp.SubscriptionPlanId == planId, cancellationToken);
    }

    public async Task<SubscriptionPlan?> GetByPlanTypeAsync(SubscriptionPlanType planType, CancellationToken cancellationToken)
    {
        var plans = await GetAllActiveAsync(cancellationToken);
        return plans.FirstOrDefault(sp => sp.PlanType == planType);
    }

    public async Task<SubscriptionPlan?> GetDefaultPlanForUserTypeAsync(bool isProfessional, CancellationToken cancellationToken)
    {
        var plans = await GetAllActiveAsync(cancellationToken);
        
        if (isProfessional)
        {
            return plans.FirstOrDefault(sp => 
                sp.PlanType == SubscriptionPlanType.ProfessionalBasic && sp.IsDefault);
        }
        else
        {
            return plans.FirstOrDefault(sp => 
                sp.PlanType == SubscriptionPlanType.ClientBasic && sp.IsDefault);
        }
    }

    public async Task<SubscriptionPlan> CreateAsync(SubscriptionPlan plan, int? currentUserId, CancellationToken cancellationToken)
    {
        plan.CreatedBy = currentUserId;
        plan.CreatedAtUtc = DateTime.UtcNow;
        
        await _dbContext.SubscriptionPlans.AddAsync(plan, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        await _cache.RemoveAsync(CacheKey);
        await _cache.RemoveAsync(CacheKeyAll);
        
        return plan;
    }

    public async Task<SubscriptionPlan?> UpdateAsync(int planId, SubscriptionPlan plan, int? currentUserId, CancellationToken cancellationToken)
    {
        var existing = await _dbContext.SubscriptionPlans
            .FirstOrDefaultAsync(sp => sp.SubscriptionPlanId == planId, cancellationToken);
        
        if (existing == null)
            return null;

        // Update properties
        existing.PlanType = plan.PlanType; // Allow PlanType update
        existing.NameRo = plan.NameRo;
        existing.NameRu = plan.NameRu;
        existing.DescriptionRo = plan.DescriptionRo;
        existing.DescriptionRu = plan.DescriptionRu;
        existing.Price = plan.Price;
        existing.YearlyPrice = plan.YearlyPrice;
        existing.JobRequestsLimit = plan.JobRequestsLimit;
        existing.QuotesLimit = plan.QuotesLimit;
        existing.CommissionPercentage = plan.CommissionPercentage;
        existing.HasVerifiedBadge = plan.HasVerifiedBadge;
        existing.HasSearchPriority = plan.HasSearchPriority;
        existing.HasAdvancedStats = plan.HasAdvancedStats;
        existing.HasPriorityNotifications = plan.HasPriorityNotifications;
        existing.HasDirectChat = plan.HasDirectChat;
        existing.CanCreateUrgent = plan.CanCreateUrgent;
        existing.HasInsurance = plan.HasInsurance;
        existing.HasPrioritySupport = plan.HasPrioritySupport;
        existing.CanExportData = plan.CanExportData;
        existing.IsActive = plan.IsActive;
        existing.IsDefault = plan.IsDefault;
        existing.SortOrder = plan.SortOrder;
        existing.FeaturesJson = plan.FeaturesJson;
        existing.UpdatedBy = currentUserId;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        await _cache.RemoveAsync(CacheKey);
        await _cache.RemoveAsync(CacheKeyAll);
        
        return existing;
    }

    public async Task<bool> DeleteAsync(int planId, CancellationToken cancellationToken)
    {
        var rowsAffected = await _dbContext.SubscriptionPlans
            .Where(sp => sp.SubscriptionPlanId == planId)
            .ExecuteDeleteAsync(cancellationToken);
        
        if (rowsAffected > 0)
        {
            await _cache.RemoveAsync(CacheKey);
            await _cache.RemoveAsync(CacheKeyAll);
        }
        
        return rowsAffected > 0;
    }
}
