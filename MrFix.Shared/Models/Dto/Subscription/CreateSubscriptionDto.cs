namespace MrFix.Shared.Models.Dto.Subscription;

public class CreateSubscriptionDto
{
    public int SubscriptionPlanId { get; set; }
    public bool IsYearly { get; set; } = false;
}
