namespace MrFix.Repositories_.Repositories.RefreshTokenRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Models.Tables;

public class RefreshTokenRepository(ApplicationDbContext dbContext) : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken)
    {
        return await _dbContext.RefreshTokens
            .AsNoTracking()
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
    }

    public async Task<RefreshToken?> GetActiveByTokenAsync(string token, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        return await _dbContext.RefreshTokens
            .AsNoTracking()
            .Include(rt => rt.User)
            .Where(rt => rt.Token == token && rt.RevokedAt == null && rt.ExpiresAt > now)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        return await _dbContext.RefreshTokens
            .AsNoTracking()
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > now)
            .OrderByDescending(rt => rt.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        await _dbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        return refreshToken;
    }

    public async Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        _dbContext.RefreshTokens.Update(refreshToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
    }

    public async Task RevokeAsync(string token, string? replacedByToken, CancellationToken cancellationToken)
    {
        RefreshToken? refreshToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

        if (refreshToken != null)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.ReplacedByToken = replacedByToken;
            // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        }
    }

    public async Task RevokeAllByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        List<RefreshToken> tokens = await _dbContext.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > now)
            .ToListAsync(cancellationToken);

        foreach (RefreshToken token in tokens)
        {
            token.RevokedAt = now;
        }

        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
    }

    public async Task DeleteExpiredAsync(CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        List<RefreshToken> expiredTokens = await _dbContext.RefreshTokens
            .Where(rt => rt.ExpiresAt <= now)
            .ToListAsync(cancellationToken);

        if (expiredTokens.Any())
        {
            _dbContext.RefreshTokens.RemoveRange(expiredTokens);
            // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        }
    }

    public async Task<int> GetActiveTokenCountByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        return await _dbContext.RefreshTokens
            .CountAsync(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > now, cancellationToken);
    }
}
