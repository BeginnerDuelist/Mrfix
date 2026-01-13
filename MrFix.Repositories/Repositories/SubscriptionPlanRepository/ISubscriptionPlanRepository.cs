namespace MrFix.Repositories_.Repositories.SubscriptionPlanRepository;

using MrFix.Shared.Models.Tables;
using MrFix.Shared.Enums;

public interface ISubscriptionPlanRepository
{
    Task<List<SubscriptionPlan>> GetAllActiveAsync(CancellationToken cancellationToken);
    Task<List<SubscriptionPlan>> GetAllForAdminAsync(CancellationToken cancellationToken);
    Task<SubscriptionPlan?> GetByIdAsync(int planId, CancellationToken cancellationToken);
    Task<SubscriptionPlan?> GetByPlanTypeAsync(SubscriptionPlanType planType, CancellationToken cancellationToken);
    Task<SubscriptionPlan?> GetDefaultPlanForUserTypeAsync(bool isProfessional, CancellationToken cancellationToken);
    Task<SubscriptionPlan> CreateAsync(SubscriptionPlan plan, int? currentUserId, CancellationToken cancellationToken);
    Task<SubscriptionPlan?> UpdateAsync(int planId, SubscriptionPlan plan, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int planId, CancellationToken cancellationToken);
}
