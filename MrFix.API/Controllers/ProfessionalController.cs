namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Models.Dto.Professional;
using MrFix.Shared.Models.Dto.Review;
using MrFix.Services.Services.ProfessionalService;
using MrFix.Services.Services.ReviewService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class ProfessionalController(
    IProfessionalService professionalService,
    IReviewService reviewService,
    IUserContextService userContextService) : BaseController
{
    private readonly IProfessionalService _professionalService = professionalService;
    private readonly IReviewService _reviewService = reviewService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] ProfessionalSearchDto search, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _professionalService.SearchAsync(search, cancellationToken));
    }

    [HttpGet("{professionalProfileId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetProfessionalProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int professionalProfileId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _professionalService.GetByIdAsync(professionalProfileId, cancellationToken));
    }

    [HttpGet("my-profile")]
    [Authorize]
    [ProducesResponseType(typeof(GetProfessionalProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _professionalService.GetCurrentUserProfileAsync(
            await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpPost("profile")]
    [HttpPut("profile")]
    [Authorize]
    [ProducesResponseType(typeof(GetProfessionalProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrUpdateProfile([FromBody] ProfessionalProfileDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _professionalService.CreateOrUpdateProfileAsync(
            await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpGet("{professionalProfileId:int}/reviews")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviews(int professionalProfileId, [FromQuery] ReviewSearchDto search, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _reviewService.GetByProfessionalAsync(professionalProfileId, search, cancellationToken));
    }
}





