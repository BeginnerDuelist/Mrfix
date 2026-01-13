namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using MrFix.Shared.Authorization.CheckPermissionRequirement;
using MrFix.Shared.Models.Dto.Avatar;
using MrFix.Shared.Models.Dto.User;
using MrFix.Services.Services.UserContextService;
using MrFix.Services.Services.UserService;
using Permission = MrFix.Shared.Constants.Permission;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController(IUserService userService, IUserContextService userContextService) : BaseController
{
    private readonly IUserService _userService = userService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet("avatar")]
    [ProducesResponseType(typeof(AvatarDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUserAvatar(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.GetAvatarAsync(await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpGet("avatar/{storageReference}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAvatarFile(string storageReference)
    { 
        Stream? stream = await _userService.GetAvatarStreamAsync(storageReference);
        if (stream is null)
        {
            return NotFound();
        }

        new FileExtensionContentTypeProvider().TryGetContentType(storageReference, out string? mimeType);
        return new FileStreamResult(stream, mimeType ?? "application/octet-stream");
    }

    [HttpPost("avatar")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(AvatarDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateAvatar([FromForm] UploadAvatarDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.UpdateAvatarAsync(await _userContextService.TryGetCurrentUserIdAsync(), request.File, cancellationToken));
    }

    [HttpDelete("avatar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteAvatar(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.DeleteAvatarAsync(await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpGet("profile/{userId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetUserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile(int userId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.GetProfileAsync(userId, cancellationToken));
    }

    [HttpPut("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.UpdateProfileAsync(await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpPost("change-email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.ChangeEmailAsync(await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpPost("change-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.ChangePasswordAsync(await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpGet("all")]
    [CheckPermission(Permission.ManageUsers)]
    [ProducesResponseType(typeof(List<UserListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.GetAllUsersAsync(cancellationToken));
    }

    [HttpPatch("{userId:int}/status")]
    [CheckPermission(Permission.ManageUsers)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUserStatus(int userId, [FromBody] UpdateUserStatusDto dto, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.UpdateUserStatusAsync(userId, dto.IsActive, cancellationToken));
    }

    [HttpDelete("{userId:int}")]
    [CheckPermission(Permission.ManageUsers)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteUser(int userId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _userService.DeleteUserAsync(userId, cancellationToken));
    }
}
