namespace MrFix.Services.Services.UserContextService;

public interface IUserContextService
{
    bool IsAuthenticated();
    Task<int?> GetCurrentUserIdAsync();
    Task<int> TryGetCurrentUserIdAsync();
}
