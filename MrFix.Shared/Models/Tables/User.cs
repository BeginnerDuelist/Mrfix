namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

public class User : BaseTable
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? AvatarStorageReference { get; set; }
    public bool EmailVerified { get; set; } = false;
    public bool PhoneVerified { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public Language PreferredLanguage { get; set; } = Language.Ro;

    // Navigation properties
    public ICollection<UserCompanyRole> UserCompanyRoles { get; set; } = new List<UserCompanyRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<UsageLimit> UsageLimits { get; set; } = new List<UsageLimit>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<PremiumFeature> PremiumFeatures { get; set; } = new List<PremiumFeature>();


    public User()
    {
        
    }
}
