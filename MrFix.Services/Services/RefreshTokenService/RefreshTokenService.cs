namespace MrFix.Services.Services.RefreshTokenService;

using MrFix.Services.Services.JwtTokenService;
using MrFix.Shared.Models.Dto.RefreshToken;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.RefreshTokenRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.Extensions.Logging;

public class RefreshTokenService(
    IRefreshTokenRepository refreshTokenRepository,
    IRoleRepository roleRepository,
    IJwtTokenService jwtTokenService,
    IUnitOfWork unitOfWork,
    ILogger<RefreshTokenService> logger) : IRefreshTokenService
{
    private readonly IRefreshTokenRepository _refreshTokenRepository = refreshTokenRepository;
    private readonly IRoleRepository _roleRepository = roleRepository;
    private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<RefreshTokenService> _logger = logger;

    private const int RefreshTokenExpiryDays = 7;
    private const int MaxActiveTokensPerUser = 5;

    public async Task<RefreshToken> CreateRefreshTokenAsync(
        User user,
        string? deviceInfo,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Check if user has too many active tokens and revoke oldest ones
            int activeTokenCount = await _refreshTokenRepository.GetActiveTokenCountByUserIdAsync(user.UserId, cancellationToken);
            if (activeTokenCount >= MaxActiveTokensPerUser)
            {
                // Revoke all existing tokens for security
                await _refreshTokenRepository.RevokeAllByUserIdAsync(user.UserId, cancellationToken);
                _logger.LogInformation("Revoked all tokens for user {UserId} due to max token limit", user.UserId);
            }

            string tokenValue = _jwtTokenService.CreateRefreshToken();

            RefreshToken refreshToken = new RefreshToken
            {
                UserId = user.UserId,
                Token = tokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays),
                CreatedAt = DateTime.UtcNow,
                DeviceInfo = deviceInfo,
                IpAddress = ipAddress
            };

            RefreshToken createdToken = await _refreshTokenRepository.CreateAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation("Created refresh token for user {UserId}", user.UserId);

            return createdToken;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating refresh token for user {UserId}", user.UserId);
            throw;
        }
    }

    public async Task<(bool success, RefreshTokenResponseDto? response, string? error)> RefreshAccessTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        RefreshToken? existingToken = await _refreshTokenRepository.GetActiveByTokenAsync(refreshToken, cancellationToken);

        if (existingToken == null)
        {
            _logger.LogWarning("Refresh token not found or inactive: {Token}", refreshToken[..Math.Min(10, refreshToken.Length)]);
            return (false, null, "Invalid or expired refresh token");
        }

        User user = existingToken.User;
        List<Role> roles = await _roleRepository.GetUserRolesAsync(user.UserId, cancellationToken);

        // Create new access token
        (string accessToken, DateTime expiresAt) = _jwtTokenService.CreateAccessToken(user, roles);

        RefreshTokenResponseDto response = new RefreshTokenResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpires = expiresAt
        };

        _logger.LogInformation("Refreshed access token for user {UserId}", user.UserId);
        return (true, response, null);
    }

    public async Task<bool> RevokeTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            RefreshToken? existingToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken, cancellationToken);

            if (existingToken == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogWarning("Attempted to revoke non-existent token");
                return false;
            }

            if (existingToken.IsRevoked)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogWarning("Token already revoked for user {UserId}", existingToken.UserId);
                return false;
            }

            await _refreshTokenRepository.RevokeAsync(refreshToken, null, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation("Revoked refresh token for user {UserId}", existingToken.UserId);

            return true;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error revoking refresh token");
            throw;
        }
    }

    public async Task<int> RevokeAllUserTokensAsync(int userId, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            List<RefreshToken> activeTokens = await _refreshTokenRepository.GetActiveByUserIdAsync(userId, cancellationToken);
            int count = activeTokens.Count;

            if (count > 0)
            {
                await _refreshTokenRepository.RevokeAllByUserIdAsync(userId, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                _logger.LogInformation("Revoked {Count} tokens for user {UserId}", count, userId);
            }
            else
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            }

            return count;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error revoking all tokens for user {UserId}", userId);
            throw;
        }
    }

    public async Task CleanupExpiredTokensAsync(CancellationToken cancellationToken)
    {
        await _refreshTokenRepository.DeleteExpiredAsync(cancellationToken);
        _logger.LogInformation("Cleaned up expired refresh tokens");
    }
}




