namespace MrFix.Services.Services.OAuthCallbackService;

using System.Security.Claims;
using Microsoft.Extensions.Logging;
using MrFix.Services.Services.AuthService;
using MrFix.Services.Services.JwtTokenService;
using MrFix.Services.Services.RefreshTokenService;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Auth;
using MrFix.Shared.Models.Dto.User;
using MrFix.Shared.Models.Tables;

public class OAuthCallbackService : IOAuthCallbackService
{
    private readonly IAuthService _authService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ILogger<OAuthCallbackService> _logger;

    public OAuthCallbackService(
        IAuthService authService,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService,
        ILogger<OAuthCallbackService> logger)
    {
        _authService = authService;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
        _logger = logger;
    }

    public async Task<OAuthCallbackResult> ProcessCallbackAsync(
        ClaimsPrincipal principal,
        string provider,
        string? deviceInfo,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Claim>? claims = principal?.Claims;
        string? email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        string? name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        string? providerId = claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(providerId))
        {
            _logger.LogWarning("Missing user information from {Provider} OAuth callback", provider);
            return new OAuthCallbackResult
            {
                Success = false,
                ErrorCode = "missing_user_info"
            };
        }

        (bool success, User? user, List<Role>? roles, Dictionary<string, string>? errors) result = 
            await _authService.OAuthAuthAsync(email, name, providerId, provider, cancellationToken);

        if (!result.success || result.user is null || result.roles is null)
        {
            _logger.LogError("Failed to create or retrieve user for {Provider} authentication. Email: {Email}", provider, email);
            return new OAuthCallbackResult
            {
                Success = false,
                ErrorCode = "user_creation_failed"
            };
        }

        User user = result.user;
        List<Role> roles = result.roles;

        // Create access token
        (string accessToken, DateTime expiresAt) = _jwtTokenService.CreateAccessToken(user, roles);

        if (string.IsNullOrEmpty(accessToken))
        {
            _logger.LogError("Failed to generate JWT token for user {UserId}", user.UserId);
            return new OAuthCallbackResult
            {
                Success = false,
                ErrorCode = "token_generation_failed"
            };
        }

        // Create refresh token
        RefreshToken refreshToken = await _refreshTokenService.CreateRefreshTokenAsync(
            user, 
            deviceInfo, 
            ipAddress, 
            cancellationToken);

        Role? primaryRole = roles.OrderBy(r => r.RoleId).FirstOrDefault();

        AuthDto authData = new AuthDto
        {
            AccessToken = accessToken,
            AccessTokenExpires = expiresAt,
            RefreshToken = refreshToken.Token,
            User = new UserInfoDto
            {
                UserId = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Role = primaryRole?.Name ?? "User",
                RoleId = primaryRole?.RoleId ?? 2,
                AvatarUrl = user.AvatarStorageReference,
                EmailVerified = user.EmailVerified,
                PhoneVerified = user.PhoneVerified,
                PreferredLanguage = user.PreferredLanguage,
                HasProfessionalProfile = false,
                ProfessionalId = null
            }
        };

        _logger.LogInformation("Successfully processed {Provider} OAuth callback for user {UserId} (email: {Email})", provider, user.UserId, email);

        return new OAuthCallbackResult
        {
            Success = true,
            AuthData = authData
        };
    }
}

