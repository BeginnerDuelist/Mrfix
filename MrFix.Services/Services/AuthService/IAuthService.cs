namespace MrFix.Services.Services.AuthService;

using MrFix.Shared.Models.Dto.Auth;
using MrFix.Shared.Models.Dto.RefreshToken;
using MrFix.Shared.Models.Dto.User;
using MrFix.Shared.Models.Tables;

public interface IAuthService
{
    Task<(bool success, AuthDto? response, Dictionary<string, string>? errors)> RegisterAsync(
        RegisterDto request, 
        CancellationToken cancellationToken);

    Task<(bool success, AuthDto? response, Dictionary<string, string>? errors)> LoginAsync(
        LoginDto request, 
        CancellationToken cancellationToken);

    Task<(bool success, User? user, List<Role>? roles, Dictionary<string, string>? errors)> OAuthAuthAsync(
        string email, 
        string name, 
        string providerId, 
        string provider, 
        CancellationToken cancellationToken);

    Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken);
    
    Task<UserInfoDto?> GetUserInfoAsync(int userId, CancellationToken cancellationToken);

    Task<(bool success, RefreshTokenResponseDto? response, Dictionary<string, string>? errors)> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken);

    Task<bool> LogoutAsync(string? refreshToken, CancellationToken cancellationToken);

    Task<int> LogoutAllAsync(int userId, CancellationToken cancellationToken);
}


