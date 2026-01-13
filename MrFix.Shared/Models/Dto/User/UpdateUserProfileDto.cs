namespace MrFix.Shared.Models.Dto.User;

using MrFix.Shared.Enums;

public class UpdateUserProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public Language PreferredLanguage { get; set; } = Language.Ro;
}

