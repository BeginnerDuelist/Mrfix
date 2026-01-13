namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Location;
using MrFix.Services.Services.LocationService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class LocationController : BaseController
{
    private readonly ILocationService _locationService;
    private readonly IUserContextService _userContextService;

    public LocationController(ILocationService locationService, IUserContextService userContextService)
    {
        _locationService = locationService;
        _userContextService = userContextService;
    }

    [HttpGet("districts")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PaginatedResponse<DistrictDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDistricts([FromQuery] PaginatedRequest request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.GetDistrictsAsync(request, cancellationToken));
    }

    [HttpGet("districts/{districtId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DistrictDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDistrictById(int districtId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.GetDistrictByIdAsync(districtId, cancellationToken));
    }

    [HttpPost("districts")]
    [HttpPut("districts/{districtId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(DistrictDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertDistrict(int? districtId, [FromBody] UpsertDistrictDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.TryUpsertDistrictAsync(districtId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("districts/{districtId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDistrict(int districtId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.TryDeleteDistrictAsync(districtId, cancellationToken));
    }

    [HttpGet("districts/{districtId:int}/localities")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PaginatedResponse<LocalityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLocalitiesByDistrictId(int districtId, [FromQuery] PaginatedRequest request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.GetLocalitiesAsync(districtId, request, cancellationToken));
    }

    [HttpGet("localities/{localityId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LocalityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLocalityById(int localityId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.GetLocalityByIdAsync(localityId, cancellationToken));
    }

    [HttpPost("localities")]
    [HttpPut("localities/{localityId:int}")]
    [Authorize(RoleNames.Admin)]
    [ProducesResponseType(typeof(LocalityDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertLocality(int? localityId, [FromBody] UpsertLocalityDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.TryUpsertLocalityAsync(localityId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("localities/{localityId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteLocality(int localityId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _locationService.TryDeleteLocalityAsync(localityId, cancellationToken));
    }
}
