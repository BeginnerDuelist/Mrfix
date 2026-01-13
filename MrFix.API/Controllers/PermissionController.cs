namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Authorization.CheckPermissionRequirement;
using MrFix.Shared.Models.Dto.Permission;
using MrFix.Services.Services.PermissionService;
using Permission = MrFix.Shared.Constants.Permission;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PermissionController(IPermissionService permissionService) : BaseController
{
    private readonly IPermissionService _permissionService = permissionService;

    [HttpGet("all")]
    [CheckPermission(Permission.ManageRoles)]
    [ProducesResponseType(typeof(List<PermissionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllPermissions(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _permissionService.GetAllPermissionsAsync(cancellationToken));
    }
}
