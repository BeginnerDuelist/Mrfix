namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Models.Dto.Favorite;
using MrFix.Services.Services.FavoriteService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoriteController(IFavoriteService favoriteService, IUserContextService userContextService) : BaseController
{
    private readonly IFavoriteService _favoriteService = favoriteService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyFavorites([FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken cancellationToken = default)
    {
        return DynamicResultResponse(await _favoriteService.GetUserFavoritesAsync(await _userContextService.TryGetCurrentUserIdAsync(), page, pageSize, cancellationToken));
    }

    [HttpPost("{professionalProfileId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddFavorite(int professionalProfileId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _favoriteService.AddFavoriteAsync(await _userContextService.TryGetCurrentUserIdAsync(), professionalProfileId, cancellationToken));
    }

    [HttpDelete("{professionalProfileId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoveFavorite(int professionalProfileId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _favoriteService.RemoveFavoriteAsync(await _userContextService.TryGetCurrentUserIdAsync(), professionalProfileId, cancellationToken));
    }

    [HttpGet("{professionalProfileId:int}/check")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> IsFavorite(int professionalProfileId, CancellationToken cancellationToken)
    {
        bool isFavorite = await _favoriteService.IsFavoriteAsync(await _userContextService.TryGetCurrentUserIdAsync(), professionalProfileId, cancellationToken);
        return Ok(new { isFavorite });
    }
}




