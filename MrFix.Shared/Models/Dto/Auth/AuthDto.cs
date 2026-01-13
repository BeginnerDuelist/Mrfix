namespace MrFix.Shared.Models.Dto.Auth;

using MrFix.Shared.Models.Dto.User;

public class AuthDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpires { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public UserInfoDto User { get; set; } = null!;
}