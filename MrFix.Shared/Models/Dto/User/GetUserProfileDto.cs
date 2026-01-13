namespace MrFix.Shared.Models.Dto.User;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class GetUserProfileDto
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? AvatarUrl { get; set; }
    public bool EmailVerified { get; set; }
    public bool PhoneVerified { get; set; }
    public Language PreferredLanguage { get; set; } = Language.Ro;
    public string Role { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Statistics
    public int TotalReviews { get; set; }
    public int TotalJobRequests { get; set; }
    public bool HasProfessionalProfile { get; set; }
    public int? ProfessionalProfileId { get; set; }

    public GetUserProfileDto(User u)
    {
        UserId = u.UserId;
        Email = u.Email;
        FullName = u.FullName;
        PhoneNumber = u.PhoneNumber;
        AvatarUrl = u.AvatarStorageReference;
        EmailVerified = u.EmailVerified;
        PhoneVerified = u.PhoneVerified;
        PreferredLanguage = u.PreferredLanguage;
        CreatedAtUtc = u.CreatedAtUtc;
        UpdatedAtUtc = u.UpdatedAtUtc;
        Role = u.UserCompanyRoles.Select(ucr => ucr.Role.Name).FirstOrDefault();
    }
}


