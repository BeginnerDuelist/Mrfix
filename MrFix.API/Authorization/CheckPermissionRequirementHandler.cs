#region

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using MrFix.Shared.Authorization.Filter.Base;
using MrFix.Repositories_.Repositories.UserRepository;
using MrFix.Services.Services.UserContextService;
using Microsoft.Extensions.Logging;
using MrFix.Shared.Authorization.CheckPermissionRequirement;

#endregion

namespace MrFix.API.Authorization;

public class CheckPermissionRequirementHandler : AttributeAuthorizationHandler<
    CheckPermissionRequirement, CheckPermissionAttribute>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserRepository _userRepository;
    private readonly IUserContextService _userContextService;
    private readonly ILogger<CheckPermissionRequirementHandler> _logger;

    public CheckPermissionRequirementHandler(
        IHttpContextAccessor httpContextAccessor,
        IUserRepository userRepository,
        IUserContextService userContextService,
        ILogger<CheckPermissionRequirementHandler> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;
        _userContextService = userContextService;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CheckPermissionRequirement requirement,
        CheckPermissionAttribute attribute)
    {
        bool checkPassed = false;

        if (_userContextService.IsAuthenticated())
        {
            int? userId = await _userContextService.GetCurrentUserIdAsync();
            if (userId.HasValue)
            {
                int? companyId = _httpContextAccessor.HttpContext?.Session.GetInt32("CompanyId");
                bool allPermissionsRequired = attribute.AllPermissions;

                checkPassed = allPermissionsRequired;

                foreach (string permissionCode in attribute.Permissions)
                {
                    bool hasPermission = await _userRepository.UserHasPermissionAsync(
                        userId.Value,
                        permissionCode,
                        companyId,
                        strict: false,
                        CancellationToken.None);

                    if (allPermissionsRequired)
                    {
                        if (!hasPermission)
                        {
                            _logger.LogWarning(
                                $"User {userId.Value} denied access: missing permission '{permissionCode}'");
                            checkPassed = false;
                            break;
                        }
                    }
                    else
                    {
                        if (hasPermission)
                        {
                            checkPassed = true;
                            break;
                        }
                    }
                }

                if (!checkPassed && !allPermissionsRequired)
                {
                    _logger.LogWarning(
                        $"User {userId.Value} denied access: missing any of permissions [{string.Join(", ", attribute.Permissions)}]");
                }
            }
        }

        if (checkPassed)
        {
            context.Succeed(requirement);
        }
    }
}
