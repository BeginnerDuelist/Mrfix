namespace MrFix.Services.Services.AuthService;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Auth;
using MrFix.Shared.Models.Dto.RefreshToken;
using MrFix.Shared.Models.Dto.User;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.RefreshTokenRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using MrFix.Repositories_.Repositories.UserRepository;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using MrFix.Services.Services.RefreshTokenService;
using MrFix.Services.Services.JwtTokenService;
using Microsoft.Extensions.Logging;

public class AuthService(
    IUserRepository userRepository, 
    IRoleRepository roleRepository,
    IRefreshTokenService refreshTokenService,
    IJwtTokenService jwtTokenService,
    IUnitOfWork unitOfWork,
    IHttpContextAccessor httpContextAccessor,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IRoleRepository _roleRepository = roleRepository;
    private readonly IRefreshTokenService _refreshTokenService = refreshTokenService;
    private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly ILogger<AuthService> _logger = logger;

    private const string DefaultRoleName = "User";
    private const int DefaultRoleId = 2; // User role ID from seed data

    public async Task<(bool success, AuthDto? response, Dictionary<string, string>? errors)> RegisterAsync(
        RegisterDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            string normalizedEmail = request.Email.Trim();

            User? existingUser = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
            if (existingUser is not null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return (false, null, new Dictionary<string, string> 
                { 
                    { "Email", "An account with this email already exists." } 
                });
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            User user = new User
            {
                Email = normalizedEmail,
                FullName = request.FullName.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
                PasswordHash = hashedPassword,
                EmailVerified = false,
                PhoneVerified = false,
                PreferredLanguage = Language.Ro,
                CreatedAtUtc = DateTime.UtcNow
            };

            User createdUser = await _userRepository.AddAsync(user, cancellationToken);

            // Assign default User role
            await _roleRepository.AddUserRoleAsync(createdUser.UserId, DefaultRoleId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            List<Role> roles = await _roleRepository.GetUserRolesAsync(createdUser.UserId, cancellationToken);

            // Create tokens and refresh token
            AuthDto authResponse = await CreateAuthResponseAsync(createdUser, roles, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation("New user {UserId} registered with email {Email}.", createdUser.UserId, createdUser.Email);

            return (true, authResponse, null);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error during user registration");
            throw;
        }
    }

    public async Task<(bool success, AuthDto? response, Dictionary<string, string>? errors)> LoginAsync(
        LoginDto request,
        CancellationToken cancellationToken)
    {
        string normalizedEmail = request.Email.Trim();
        User? user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (user is null)
        {
            return (false, null, new Dictionary<string, string> 
            { 
                { "Credentials", "Invalid email or password." } 
            });
        }

        bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!passwordValid)
        {
            return (false, null, new Dictionary<string, string> 
            { 
                { "Credentials", "Invalid email or password." } 
            });
        }

        List<Role> roles = await _roleRepository.GetUserRolesAsync(user.UserId, cancellationToken);

        // Create tokens and refresh token
        AuthDto authResponse = await CreateAuthResponseAsync(user, roles, cancellationToken);

        _logger.LogInformation("User {UserId} logged in successfully.", user.UserId);

        return (true, authResponse, null);
    }

    public async Task<(bool success, User? user, List<Role>? roles, Dictionary<string, string>? errors)> OAuthAuthAsync(
        string email,
        string name,
        string providerId,
        string provider,
        CancellationToken cancellationToken)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();

        // Check if user already exists
        User? existingUser = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            List<Role> existingRoles = await _roleRepository.GetUserRolesAsync(existingUser.UserId, cancellationToken);
            _logger.LogInformation("Existing user {UserId} logged in with {Provider} (email: {Email}).", existingUser.UserId, provider, existingUser.Email);
            return (true, existingUser, existingRoles, null);
        }

        // User doesn't exist, create new user (signup)
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            string placeholderPasswordHash = BCrypt.Net.BCrypt.HashPassword($"{provider.ToUpperInvariant()}_AUTH_{providerId}_{DateTime.UtcNow.Ticks}");

            User newUser = new User
            {
                Email = normalizedEmail,
                FullName = name.Trim(),
                PhoneNumber = null,
                PasswordHash = placeholderPasswordHash,
                EmailVerified = true, // OAuth emails are verified by the provider
                PhoneVerified = false,
                PreferredLanguage = Language.Ro,
                CreatedAtUtc = DateTime.UtcNow
            };

            User createdUser = await _userRepository.AddAsync(newUser, cancellationToken);

            // Assign default User role
            await _roleRepository.AddUserRoleAsync(createdUser.UserId, DefaultRoleId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            List<Role> roles = await _roleRepository.GetUserRolesAsync(createdUser.UserId, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            _logger.LogInformation("New user {UserId} registered with {Provider} (email: {Email}).", createdUser.UserId, provider, createdUser.Email);

            return (true, createdUser, roles, null);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error during OAuth user creation for {Provider}", provider);
            throw;
        }
    }

    public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken);
    }

    public async Task<UserInfoDto?> GetUserInfoAsync(int userId, CancellationToken cancellationToken)
    {
        User? user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        List<Role> roles = await _roleRepository.GetUserRolesAsync(userId, cancellationToken);
        Role? primaryRole = roles.OrderBy(r => r.RoleId).FirstOrDefault();

        return new UserInfoDto
        {
            UserId = user.UserId,
            Email = user.Email,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role = primaryRole?.Name ?? DefaultRoleName,
            RoleId = primaryRole?.RoleId ?? DefaultRoleId,
            AvatarUrl = user.AvatarStorageReference,
            EmailVerified = user.EmailVerified,
            PhoneVerified = user.PhoneVerified,
            PreferredLanguage = user.PreferredLanguage,
            HasProfessionalProfile = false, // TODO: Implement when ProfessionalProfile is created
            ProfessionalId = null // TODO: Implement when ProfessionalProfile is created
        };
    }

    public async Task<(bool success, RefreshTokenResponseDto? response, Dictionary<string, string>? errors)> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return (false, null, new Dictionary<string, string>
            {
                { "RefreshToken", "Refresh token is required" }
            });
        }

        (bool success, RefreshTokenResponseDto? response, string? error) result =
            await _refreshTokenService.RefreshAccessTokenAsync(request.RefreshToken, cancellationToken);

        if (!result.success || result.response is null)
        {
            return (false, null, new Dictionary<string, string>
            {
                { "RefreshToken", result.error ?? "Invalid refresh token" }
            });
        }

        return (true, result.response, null);
    }

    public async Task<bool> LogoutAsync(string? refreshToken, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await _refreshTokenService.RevokeTokenAsync(refreshToken, cancellationToken);
            }
            _logger.LogInformation("User logged out successfully");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return false;
        }
    }

    public async Task<int> LogoutAllAsync(int userId, CancellationToken cancellationToken)
    {
        int revokedCount = await _refreshTokenService.RevokeAllUserTokensAsync(userId, cancellationToken);
        _logger.LogInformation("User {UserId} logged out from all devices. {Count} tokens revoked.", userId, revokedCount);
        return revokedCount;
    }

    private async Task<AuthDto> CreateAuthResponseAsync(
        User user, 
        List<Role> roles, 
        CancellationToken cancellationToken)
    {
        (string accessToken, DateTime expiresAt) = _jwtTokenService.CreateAccessToken(user, roles);

        string? deviceInfo = _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();
        string? ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

        RefreshToken refreshToken = await _refreshTokenService.CreateRefreshTokenAsync(
            user, 
            deviceInfo, 
            ipAddress, 
            cancellationToken);

        Role? primaryRole = roles.OrderBy(r => r.RoleId).FirstOrDefault();

        return new AuthDto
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
                Role = primaryRole?.Name ?? DefaultRoleName,
                RoleId = primaryRole?.RoleId ?? DefaultRoleId,
                AvatarUrl = user.AvatarStorageReference,
                EmailVerified = user.EmailVerified,
                PhoneVerified = user.PhoneVerified,
                PreferredLanguage = user.PreferredLanguage,
                HasProfessionalProfile = false,
                ProfessionalId = null
            }
        };
    }
}


