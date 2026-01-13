namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Models.Dto.JobRequest;
using MrFix.Shared.Models.Dto.Quote;
using MrFix.Services.Services.JobRequestService;
using MrFix.Services.Services.QuoteResponseService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class JobRequestController(
    IJobRequestService jobRequestService,
    IQuoteResponseService quoteResponseService,
    IUserContextService userContextService) : BaseController
{
    private readonly IJobRequestService _jobRequestService = jobRequestService;
    private readonly IQuoteResponseService _quoteResponseService = quoteResponseService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] JobRequestSearchDto search, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _jobRequestService.SearchAsync(search, cancellationToken));
    }

    [HttpGet("{jobRequestId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetJobRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int jobRequestId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _jobRequestService.GetByIdAsync(jobRequestId, cancellationToken));
    }

    [HttpGet("my-requests")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyRequests([FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken cancellationToken = default)
    {
        return DynamicResultResponse(await _jobRequestService.GetUserJobRequestsAsync(
            await _userContextService.TryGetCurrentUserIdAsync(), page, pageSize, cancellationToken));
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(GetJobRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateJobRequestDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _jobRequestService.CreateAsync(
            await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpPatch("{jobRequestId:int}/status")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStatus(int jobRequestId, [FromBody] UpdateJobRequestStatusDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _jobRequestService.UpdateStatusAsync(
            jobRequestId, await _userContextService.TryGetCurrentUserIdAsync(), request.Status, cancellationToken));
    }

    [HttpDelete("{jobRequestId:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(int jobRequestId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _jobRequestService.DeleteAsync(jobRequestId, await _userContextService.TryGetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpGet("{jobRequestId:int}/quotes")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetQuotes(int jobRequestId, [FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken cancellationToken = default)
    {
        return DynamicResultResponse(await _quoteResponseService.GetByJobRequestAsync(jobRequestId, page, pageSize, cancellationToken));
    }
}





