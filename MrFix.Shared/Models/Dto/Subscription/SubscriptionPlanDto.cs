namespace MrFix.Shared.Models.Dto.Subscription;

using MrFix.Shared.Enums;

public class SubscriptionPlanDto
{
    public int SubscriptionPlanId { get; set; }
    public SubscriptionPlanType PlanType { get; set; }
    public string NameRo { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string? DescriptionRo { get; set; }
    public string? DescriptionRu { get; set; }
    public decimal Price { get; set; }
    public decimal? YearlyPrice { get; set; }
    public int? JobRequestsLimit { get; set; }
    public int? QuotesLimit { get; set; }
    public decimal CommissionPercentage { get; set; }
    public bool HasVerifiedBadge { get; set; }
    public bool HasSearchPriority { get; set; }
    public bool HasAdvancedStats { get; set; }
    public bool HasPriorityNotifications { get; set; }
    public bool HasDirectChat { get; set; }
    public bool CanCreateUrgent { get; set; }
    public bool HasInsurance { get; set; }
    public bool HasPrioritySupport { get; set; }
    public bool CanExportData { get; set; }
    public bool IsActive { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
}
