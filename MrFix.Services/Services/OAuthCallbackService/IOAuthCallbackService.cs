namespace MrFix.Services.Services.OAuthCallbackService;

using System.Security.Claims;
using MrFix.Shared.Models.Dto.Auth;

public interface IOAuthCallbackService
{
    Task<OAuthCallbackResult> ProcessCallbackAsync(
        ClaimsPrincipal principal,
        string provider,
        string? deviceInfo,
        string? ipAddress,
        CancellationToken cancellationToken = default);
}

public class OAuthCallbackResult
{
    public bool Success { get; set; }
    public AuthDto? AuthData { get; set; }
    public string? ErrorCode { get; set; }
}

