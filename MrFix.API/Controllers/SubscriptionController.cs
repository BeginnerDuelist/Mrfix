namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.SubscriptionService;
using MrFix.Services.Services.UserContextService;
using MrFix.Shared.Models.Dto.Subscription;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionController : BaseController
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IUserContextService _userContextService;

    public SubscriptionController(
        ISubscriptionService subscriptionService,
        IUserContextService userContextService)
    {
        _subscriptionService = subscriptionService;
        _userContextService = userContextService;
    }

    #region Subscription Plans (Public)

    /// <summary>
    /// Obține toate planurile de abonament active
    /// </summary>
    [HttpGet("plans")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionPlanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPlans(CancellationToken cancellationToken)
    {
        var plans = await _subscriptionService.GetAllActivePlansAsync(cancellationToken);
        return DynamicResultResponse(plans);
    }

    /// <summary>
    /// Obține un plan specific după ID
    /// </summary>
    [HttpGet("plans/{planId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SubscriptionPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlanById(int planId, CancellationToken cancellationToken)
    {
        var plan = await _subscriptionService.GetPlanByIdAsync(planId, cancellationToken);
        return DynamicResultResponse(plan);
    }

    #endregion

    #region User Subscriptions

    /// <summary>
    /// Obține statusul abonamentului utilizatorului curent
    /// </summary>
    [HttpGet("my-status")]
    [ProducesResponseType(typeof(UserSubscriptionStatusDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMySubscriptionStatus(CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        if (userId == null)
            return Unauthorized();

        var status = await _subscriptionService.GetUserSubscriptionStatusAsync(userId.Value, cancellationToken);
        return Ok(status);
    }

    /// <summary>
    /// Obține abonamentul activ al utilizatorului curent
    /// </summary>
    [HttpGet("my-subscription")]
    [ProducesResponseType(typeof(SubscriptionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMySubscription(CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        if (userId == null)
            return Unauthorized();

        var subscription = await _subscriptionService.GetActiveSubscriptionAsync(userId.Value, cancellationToken);
        return DynamicResultResponse(subscription);
    }

    /// <summary>
    /// Obține istoricul abonamentelor utilizatorului curent
    /// </summary>
    [HttpGet("my-history")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMySubscriptionHistory(CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        if (userId == null)
            return Unauthorized();

        var history = await _subscriptionService.GetSubscriptionHistoryAsync(userId.Value, cancellationToken);
        return DynamicResultResponse(history);
    }

    /// <summary>
    /// Creează un abonament nou pentru utilizatorul curent
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SubscriptionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSubscription(
        [FromBody] CreateSubscriptionDto request, 
        CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        if (userId == null)
            return Unauthorized();

        var result = await _subscriptionService.CreateSubscriptionAsync(
            userId.Value, 
            request, 
            userId, 
            cancellationToken);

        return DynamicResultResponse(result);
    }

    /// <summary>
    /// Anulează abonamentul utilizatorului curent
    /// </summary>
    [HttpPost("{subscriptionId:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelSubscription(
        int subscriptionId,
        [FromBody] CancelSubscriptionDto request,
        CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        if (userId == null)
            return Unauthorized();

        var result = await _subscriptionService.CancelSubscriptionAsync(
            userId.Value,
            subscriptionId,
            request,
            userId,
            cancellationToken);

        return DynamicResultResponse(result);
    }

    #endregion
}
