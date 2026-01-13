namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Quotes;
using MrFix.Services.Services.QuoteService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class QuotesController : BaseController
{
    private readonly IQuoteService _quoteService;
    private readonly IUserContextService _userContextService;

    public QuotesController(IQuoteService quoteService, IUserContextService userContextService)
    {
        _quoteService = quoteService;
        _userContextService = userContextService;
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(IEnumerable<QuoteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllQuotes(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.GetAllQuotesAsync(cancellationToken));
    }

    [HttpGet("{quoteId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuoteById(int quoteId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.GetQuoteByIdAsync(quoteId, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateQuote([FromBody] CreateQuoteDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.TryUpsertQuoteAsync(request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpPut("{quoteId:int}/status")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateQuoteStatus(int quoteId, [FromBody] UpdateQuoteStatusDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.TryUpdateQuoteStatusAsync(quoteId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("{quoteId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteQuote(int quoteId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.TryDeleteQuoteAsync(quoteId, cancellationToken));
    }

    [HttpGet("{quoteId:int}/address")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(QuoteAddressDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [AllowAnonymous]
    public async Task<IActionResult> GetQuoteAddress(int quoteId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.GetQuoteAddressByQuoteIdAsync(quoteId, cancellationToken));
    }

    [HttpPost("{quoteId:int}/address")]
    [HttpPut("{quoteId:int}/address/{quoteAddressId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(QuoteAddressDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpsertQuoteAddress(int quoteId, int? quoteAddressId, [FromBody] UpsertQuoteAddressDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.TryUpsertQuoteAddressAsync(quoteId, quoteAddressId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("address/{quoteAddressId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteQuoteAddress(int quoteAddressId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _quoteService.TryDeleteQuoteAddressAsync(quoteAddressId, cancellationToken));
    }
}
