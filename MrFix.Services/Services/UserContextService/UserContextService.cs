namespace MrFix.Services.Services.UserContextService;

using System.Security.Claims;
using Microsoft.AspNetCore.Http;

public class UserContextService : IUserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
    }

    public Task<int?> GetCurrentUserIdAsync()
    {
        string userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;

        if (int.TryParse(userIdClaim, out int userId))
        {
            return Task.FromResult<int?>(userId);
        }

        return Task.FromResult<int?>(null);
    }

    public async Task<int> TryGetCurrentUserIdAsync()
    {
        return (await GetCurrentUserIdAsync()).Value;
    }
}
