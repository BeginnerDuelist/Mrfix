using MrFix.Shared.Enums;

namespace MrFix.Shared.Models.Dto.User
{
    public class UserInfoDto
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string? AvatarUrl { get; set; }
        public bool EmailVerified { get; set; }
        public bool PhoneVerified { get; set; }
        public Language PreferredLanguage { get; set; } = Language.Ro;
        public bool HasProfessionalProfile { get; set; }
        public int? ProfessionalId { get; set; }
    }
}
