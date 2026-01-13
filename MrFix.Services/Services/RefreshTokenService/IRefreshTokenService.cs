namespace MrFix.Services.Services.RefreshTokenService;

using MrFix.Shared.Models.Dto.RefreshToken;
using MrFix.Shared.Models.Tables;

public interface IRefreshTokenService
{
    Task<RefreshToken> CreateRefreshTokenAsync(
        User user, 
        string? deviceInfo, 
        string? ipAddress, 
        CancellationToken cancellationToken);
    
    Task<(bool success, RefreshTokenResponseDto? response, string? error)> RefreshAccessTokenAsync(
        string refreshToken, 
        CancellationToken cancellationToken);
    
    Task<bool> RevokeTokenAsync(string refreshToken, CancellationToken cancellationToken);
    
    Task<int> RevokeAllUserTokensAsync(int userId, CancellationToken cancellationToken);
    
    Task CleanupExpiredTokensAsync(CancellationToken cancellationToken);
}








