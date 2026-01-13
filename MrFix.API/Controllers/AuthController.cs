namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Models.Dto.Auth;
using MrFix.Shared.Models.Dto.RefreshToken;
using MrFix.Shared.Models.Dto.User;
using MrFix.Services.Services.AuthService;
using MrFix.Services.Services.RefreshTokenService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService,
    IUserContextService userContextService) : BaseController
{
    private readonly IAuthService _authService = authService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _authService.RegisterAsync(request, cancellationToken));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _authService.LoginAsync(request, cancellationToken));
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _authService.RefreshTokenAsync(request, cancellationToken));
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequestDto? request, CancellationToken cancellationToken)
    {
        await _authService.LogoutAsync(request?.RefreshToken, cancellationToken);

        try
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignOutAsync(GoogleDefaults.AuthenticationScheme);
            await HttpContext.SignOutAsync(FacebookDefaults.AuthenticationScheme);
        }
        catch
        {
        }

        return Ok(new { message = "Logged out successfully" });
    }

    [HttpPost("logout-all")]
    [Authorize]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
    {
        return Ok(await _authService.LogoutAllAsync(await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserInfoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUserInfo(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _authService.GetUserInfoAsync(await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }
}

