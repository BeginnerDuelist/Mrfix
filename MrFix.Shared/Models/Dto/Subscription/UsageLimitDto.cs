namespace MrFix.Shared.Models.Dto.Subscription;

using MrFix.Shared.Enums;

public class UsageLimitDto
{
    public int UsageLimitId { get; set; }
    public UsageLimitType LimitType { get; set; }
    public int CurrentUsage { get; set; }
    public int LimitValue { get; set; }
    public DateTime ResetDate { get; set; }
    public bool IsLimitReached => CurrentUsage >= LimitValue;
}
