namespace MrFix.Services.Services.JwtTokenService;

using MrFix.Shared.Models.Tables;

public interface IJwtTokenService
{
    (string token, DateTime expiresAt) CreateAccessToken(User user, List<Role> roles);
    string CreateRefreshToken();
    int? GetUserIdFromToken(string token);
}


