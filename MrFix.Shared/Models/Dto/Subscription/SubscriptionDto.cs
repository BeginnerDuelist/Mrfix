namespace MrFix.Shared.Models.Dto.Subscription;

using MrFix.Shared.Enums;

public class SubscriptionDto
{
    public int SubscriptionId { get; set; }
    public int UserId { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool AutoRenew { get; set; }
    public DateTime? NextBillingDate { get; set; }
    public decimal PricePaid { get; set; }
    
    // Plan details
    public SubscriptionPlanDto? Plan { get; set; }
}
