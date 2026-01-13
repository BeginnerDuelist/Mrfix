namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Quote;
using MrFix.Services.Services.QuoteResponseService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class QuoteResponseController(
    IQuoteResponseService quoteResponseService,
    IUserContextService userContextService) : BaseController
{
    private readonly IQuoteResponseService _quoteResponseService = quoteResponseService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet("{quoteResponseId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetQuoteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int quoteResponseId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteResponseService.GetByIdAsync(quoteResponseId, cancellationToken));
    }

    [HttpGet("my-quotes")]
    [Authorize(Roles = RoleNames.Professional)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyQuotes([FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken cancellationToken = default)
    {
        return DynamicResultResponse(await _quoteResponseService.GetMyQuotesAsync(
            await _userContextService.TryGetCurrentUserIdAsync(), page, pageSize, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Professional)]
    [ProducesResponseType(typeof(GetQuoteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateQuoteResponseDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteResponseService.CreateAsync(
            await _userContextService.TryGetCurrentUserIdAsync(), request, cancellationToken));
    }

    [HttpPatch("{quoteResponseId:int}/withdraw")]
    [Authorize(Roles = RoleNames.Professional)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Withdraw(int quoteResponseId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteResponseService.UpdateStatusAsync(
            quoteResponseId, await _userContextService.TryGetCurrentUserIdAsync(), 
            QuoteStatus.Withdrawn, cancellationToken));
    }

    [HttpPost("{quoteResponseId:int}/accept")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Accept(int quoteResponseId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteResponseService.AcceptQuoteAsync(
            quoteResponseId,
            await _userContextService.TryGetCurrentUserIdAsync(), 
            cancellationToken));
    }
}





