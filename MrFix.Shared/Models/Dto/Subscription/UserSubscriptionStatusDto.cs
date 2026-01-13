namespace MrFix.Shared.Models.Dto.Subscription;

using MrFix.Shared.Enums;

/// <summary>
/// Status complet al abonamentului și limitelor unui utilizator
/// </summary>
public class UserSubscriptionStatusDto
{
    public bool HasActiveSubscription { get; set; }
    public SubscriptionDto? CurrentSubscription { get; set; }
    public List<UsageLimitDto> UsageLimits { get; set; } = new();
    
    // Capabilities based on current plan
    public bool CanCreateJobRequest { get; set; }
    public bool CanCreateQuote { get; set; }
    public int? RemainingJobRequests { get; set; }
    public int? RemainingQuotes { get; set; }
}
