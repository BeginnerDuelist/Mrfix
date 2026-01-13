namespace MrFix.Repositories_.Repositories.UsageLimitRepository;

using MrFix.Shared.Models.Tables;
using MrFix.Shared.Enums;

public interface IUsageLimitRepository
{
    Task<UsageLimit?> GetUserLimitAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken);
    Task<List<UsageLimit>> GetAllUserLimitsAsync(int userId, CancellationToken cancellationToken);
    Task<List<UsageLimit>> GetExpiredLimitsAsync(CancellationToken cancellationToken);
    Task<UsageLimit> CreateOrUpdateAsync(UsageLimit usageLimit, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> IncrementUsageAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken);
    Task<bool> ResetUsageAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken);
    Task<bool> CanPerformActionAsync(int userId, UsageLimitType limitType, CancellationToken cancellationToken);
}
