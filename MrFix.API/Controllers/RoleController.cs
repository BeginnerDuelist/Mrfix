namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Models.Dto.Role;
using MrFix.Services.Services.PermissionService;
using MrFix.Services.Services.RoleService;
using MrFix.Services.Services.UserContextService;
using Permission = MrFix.Shared.Constants.Permission;
using MrFix.Shared.Authorization.CheckPermissionRequirement;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoleController(IRoleService roleService, IPermissionService permissionService, IUserContextService userContextService) : BaseController
{
    private readonly IRoleService _roleService = roleService;
    private readonly IPermissionService _permissionService = permissionService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet("all")]
    [CheckPermission(Permission.ManageRoles)]
    [ProducesResponseType(typeof(List<RoleWithPermissionsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllRolesWithPermissions(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _roleService.GetAllRolesWithPermissionsAsync(cancellationToken));
    }

    [HttpPatch("{roleId:int}/status")]
    [CheckPermission(Permission.ManageRoles)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateRoleStatus(int roleId, [FromBody] UpdateRoleStatusDto dto, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _roleService.UpdateRoleStatusAsync(roleId, dto.IsActive, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpPut("{roleId:int}/permissions")]
    [CheckPermission(Permission.ManageRoles)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateRolePermissions(int roleId, [FromBody] UpdateRolePermissionsDto dto, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _permissionService.UpdateRolePermissionsAsync(roleId, dto.PermissionIds, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpPost]
    [HttpPut("{roleId:int}")]
    [CheckPermission(Permission.ManageRoles)]
    [ProducesResponseType(typeof(RoleWithPermissionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpsertRole(int? roleId, [FromBody] UpsertRoleDto dto, CancellationToken cancellationToken)
    {
        dto.RoleId = roleId;
        return DynamicResultResponse(await _roleService.UpsertRoleAsync(roleId, dto, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("{roleId:int}")]
    [CheckPermission(Permission.ManageRoles)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteRole(int roleId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _roleService.DeleteRoleAsync(roleId, cancellationToken));
    }
}
