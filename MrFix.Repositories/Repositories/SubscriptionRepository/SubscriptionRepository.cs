namespace MrFix.Repositories_.Repositories.SubscriptionRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class SubscriptionRepository(ApplicationDbContext dbContext, ICacheService cache) 
    : BaseRepository(cache), ISubscriptionRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Subscription?> GetActiveSubscriptionByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Subscriptions
            .AsNoTracking()
            .Include(s => s.SubscriptionPlan)
            .Where(s => s.UserId == userId && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Subscription?> GetByIdAsync(int subscriptionId, CancellationToken cancellationToken)
    {
        return await _dbContext.Subscriptions
            .AsNoTracking()
            .Include(s => s.SubscriptionPlan)
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId, cancellationToken);
    }

    public async Task<List<Subscription>> GetUserSubscriptionHistoryAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Subscriptions
            .AsNoTracking()
            .Include(s => s.SubscriptionPlan)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Subscription>> GetAllActiveSubscriptionsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Subscriptions
            .AsNoTracking()
            .Include(s => s.SubscriptionPlan)
            .Include(s => s.User)
            .Where(s => s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Subscription>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await _dbContext.Subscriptions
            .AsNoTracking()
            .Include(s => s.SubscriptionPlan)
            .Include(s => s.User)
            .Where(s => s.Status == SubscriptionStatus.Active && s.EndDate != null && s.EndDate < now)
            .ToListAsync(cancellationToken);
    }

    public async Task<Subscription> CreateAsync(Subscription subscription, int? currentUserId, CancellationToken cancellationToken)
    {
        subscription.CreatedBy = currentUserId;
        subscription.CreatedAtUtc = DateTime.UtcNow;
        
        await _dbContext.Subscriptions.AddAsync(subscription, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return subscription;
    }

    public async Task<Subscription?> UpdateAsync(int subscriptionId, Subscription subscription, int? currentUserId, CancellationToken cancellationToken)
    {
        var existing = await _dbContext.Subscriptions
            .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId, cancellationToken);
        
        if (existing == null)
            return null;

        existing.Status = subscription.Status;
        existing.EndDate = subscription.EndDate;
        existing.AutoRenew = subscription.AutoRenew;
        existing.NextBillingDate = subscription.NextBillingDate;
        existing.UpdatedBy = currentUserId;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return existing;
    }

    public async Task<bool> CancelSubscriptionAsync(int subscriptionId, string reason, int? currentUserId, CancellationToken cancellationToken)
    {
        var subscription = await _dbContext.Subscriptions
            .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId, cancellationToken);
        
        if (subscription == null)
            return false;

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = DateTime.UtcNow;
        subscription.CancellationReason = reason;
        subscription.AutoRenew = false;
        subscription.UpdatedBy = currentUserId;
        subscription.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return true;
    }

    public async Task<bool> UpdateSubscriptionStatusAsync(int subscriptionId, SubscriptionStatus status, CancellationToken cancellationToken)
    {
        var subscription = await _dbContext.Subscriptions
            .FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId, cancellationToken);
        
        if (subscription == null)
            return false;

        subscription.Status = status;
        subscription.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return true;
    }
}
