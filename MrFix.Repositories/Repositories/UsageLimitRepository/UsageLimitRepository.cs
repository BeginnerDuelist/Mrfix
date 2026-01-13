namespace MrFix.Repositories_.Repositories.UsageLimitRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class UsageLimitRepository(ApplicationDbContext dbContext, ICacheService cache) 
    : BaseRepository(cache), IUsageLimitRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<UsageLimit?> GetUserLimitAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken)
    {
        return await _dbContext.UsageLimits
            .AsNoTracking()
            .FirstOrDefaultAsync(ul => ul.UserId == userId && ul.LimitType == limitType, cancellationToken);
    }

    public async Task<List<UsageLimit>> GetAllUserLimitsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UsageLimits
            .AsNoTracking()
            .Where(ul => ul.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<UsageLimit>> GetExpiredLimitsAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await _dbContext.UsageLimits
            .Where(ul => ul.ResetDate < now)
            .ToListAsync(cancellationToken);
    }

    public async Task<UsageLimit> CreateOrUpdateAsync(UsageLimit usageLimit, int? currentUserId, CancellationToken cancellationToken)
    {
        var existing = await _dbContext.UsageLimits
            .FirstOrDefaultAsync(ul => ul.UserId == usageLimit.UserId && ul.LimitType == usageLimit.LimitType, cancellationToken);

        if (existing != null)
        {
            existing.LimitValue = usageLimit.LimitValue;
            existing.ResetDate = usageLimit.ResetDate;
            existing.ResetPeriodDays = usageLimit.ResetPeriodDays;
            existing.UpdatedBy = currentUserId;
            existing.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            usageLimit.CreatedBy = currentUserId;
            usageLimit.CreatedAtUtc = DateTime.UtcNow;
            await _dbContext.UsageLimits.AddAsync(usageLimit, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return existing ?? usageLimit;
    }

    public async Task<bool> IncrementUsageAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken)
    {
        var limit = await _dbContext.UsageLimits
            .FirstOrDefaultAsync(ul => ul.UserId == userId && ul.LimitType == limitType, cancellationToken);

        if (limit == null)
            return false;

        // Check if limit needs reset
        if (limit.ResetDate < DateTime.UtcNow)
        {
            limit.CurrentUsage = 0;
            limit.ResetDate = DateTime.UtcNow.AddDays(limit.ResetPeriodDays);
        }

        limit.CurrentUsage++;
        limit.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return true;
    }

    public async Task<bool> ResetUsageAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken)
    {
        var limit = await _dbContext.UsageLimits
            .FirstOrDefaultAsync(ul => ul.UserId == userId && ul.LimitType == limitType, cancellationToken);

        if (limit == null)
            return false;

        limit.CurrentUsage = 0;
        limit.ResetDate = DateTime.UtcNow.AddDays(limit.ResetPeriodDays);
        limit.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return true;
    }

    public async Task<bool> CanPerformActionAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken)
    {
        var limit = await GetUserLimitAsync(userId, limitType, cancellationToken);

        if (limit == null)
            return true; // No limit set = unlimited

        // Check if limit needs reset
        if (limit.ResetDate < DateTime.UtcNow)
        {
            return true; // Reset period passed, can perform action
        }

        return limit.CurrentUsage < limit.LimitValue;
    }
}
