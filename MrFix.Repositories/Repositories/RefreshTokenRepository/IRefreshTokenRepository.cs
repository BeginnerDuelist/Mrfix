namespace MrFix.Repositories_.Repositories.RefreshTokenRepository;

using MrFix.Shared.Models.Tables;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken);
    Task<RefreshToken?> GetActiveByTokenAsync(string token, CancellationToken cancellationToken);
    Task<List<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task<RefreshToken> CreateAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    Task RevokeAsync(string token, string? replacedByToken, CancellationToken cancellationToken);
    Task RevokeAllByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task DeleteExpiredAsync(CancellationToken cancellationToken);
    Task<int> GetActiveTokenCountByUserIdAsync(int userId, CancellationToken cancellationToken);
}
