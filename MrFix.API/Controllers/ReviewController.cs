namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Review;
using MrFix.Shared.Models.Tables;
using MrFix.Services.Services.FileStorageService;
using MrFix.Services.Services.ReviewService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class ReviewController(
    IReviewService reviewService,
    IUserContextService userContextService,
    IFileStorageService fileStorageService) : BaseController
{
    private readonly IReviewService _reviewService = reviewService;
    private readonly IUserContextService _userContextService = userContextService;
    private readonly IFileStorageService _fileStorageService = fileStorageService;

    [HttpGet("{reviewId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int reviewId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _reviewService.GetByIdAsync(reviewId, cancellationToken));
    }

    [HttpPost]
    [Authorize]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(GetReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromForm] CreateReviewDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _reviewService.CreateAsync(await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpPost("{reviewId:int}/response")]
    [Authorize(Roles = RoleNames.Professional)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddResponse(int reviewId, [FromBody] AddProfessionalResponseDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _reviewService.AddProfessionalResponseAsync(reviewId,
            await _userContextService.TryGetCurrentUserIdAsync(), request.Response, cancellationToken));
    }

    [HttpPost("{reviewId:int}/helpful")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VoteHelpful(int reviewId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _reviewService.VoteHelpfulAsync(reviewId,
            await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpGet("attachment/{storageReference}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAttachmentFile(string storageReference)
    {
        if (string.IsNullOrEmpty(storageReference))
        {
            return NotFound();
        }
        
        Stream? stream = await _fileStorageService.GetReviewAttachmentAsync(storageReference);
        if (stream is null)
        {
            return NotFound();
        }

        new FileExtensionContentTypeProvider().TryGetContentType(storageReference, out string? mimeType);
        return new FileStreamResult(stream, mimeType ?? "application/octet-stream");
    }
}



