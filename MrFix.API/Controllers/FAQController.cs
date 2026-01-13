namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Services.Services.UserContextService;
using MrFix.Services.Services.FAQService;
using MrFix.Shared.Models.Dto.FAQ;

[ApiController]
[Route("api/[controller]")]
public class FaqController : BaseController
{
    private readonly IFaqService _faqService;
    private readonly IUserContextService _userContextService;

    public FaqController(IFaqService faqService, IUserContextService userContextService)
    {
        _faqService = faqService;
        _userContextService = userContextService;
    }


    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<FaqDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllFaqs(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _faqService.GetAllFaqsAsync(cancellationToken));
    }

    [HttpGet("{faqId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FaqDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFaqById(int faqId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _faqService.GetFaqByIdAsync(faqId, cancellationToken));
    }

    [HttpPost]
    [HttpPut("{faqId:int}")]
   // [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(FaqDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [AllowAnonymous]
    public async Task<IActionResult> UpsertFaq(int? faqId, [FromBody] UpsertFaqDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _faqService.UpsertFaqAsync(faqId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("{faqId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteFaq(int faqId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _faqService.TryDeleteFaqAsync(faqId, cancellationToken));
    }
}
