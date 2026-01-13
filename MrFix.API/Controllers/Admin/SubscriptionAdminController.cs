namespace MrFix.API.Controllers.Admin;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.SubscriptionService;
using MrFix.Services.Services.UserContextService;
using MrFix.Shared.Models.Dto.Subscription;

[ApiController]
[Route("api/admin/subscriptions")]
[Authorize] // TODO: Add Admin role requirement
public class SubscriptionAdminController : BaseController
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IUserContextService _userContextService;

    public SubscriptionAdminController(
        ISubscriptionService subscriptionService,
        IUserContextService userContextService)
    {
        _subscriptionService = subscriptionService;
        _userContextService = userContextService;
    }

    #region Subscription Plans Management

    /// <summary>
    /// Obține toate planurile (inclusiv inactive) pentru admin
    /// </summary>
    [HttpGet("plans")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionPlanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPlansForAdmin(CancellationToken cancellationToken)
    {
        var plans = await _subscriptionService.GetAllPlansForAdminAsync(cancellationToken);
        return DynamicResultResponse(plans);
    }

    /// <summary>
    /// Creează un plan nou de abonament
    /// </summary>
    [HttpPost("plans")]
    [ProducesResponseType(typeof(SubscriptionPlanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePlan(
        [FromBody] SubscriptionPlanDto request,
        CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        var result = await _subscriptionService.CreateOrUpdatePlanAsync(null, request, userId, cancellationToken);
        return DynamicResultResponse(result);
    }

    /// <summary>
    /// Actualizează un plan existent de abonament
    /// </summary>
    [HttpPut("plans/{planId:int}")]
    [ProducesResponseType(typeof(SubscriptionPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePlan(
        int planId,
        [FromBody] SubscriptionPlanDto request,
        CancellationToken cancellationToken)
    {
        var userId = await _userContextService.GetCurrentUserIdAsync();
        var result = await _subscriptionService.CreateOrUpdatePlanAsync(planId, request, userId, cancellationToken);
        return DynamicResultResponse(result);
    }

    /// <summary>
    /// Șterge un plan de abonament
    /// </summary>
    [HttpDelete("plans/{planId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePlan(int planId, CancellationToken cancellationToken)
    {
        var result = await _subscriptionService.DeletePlanAsync(planId, cancellationToken);
        return DynamicResultResponse(result);
    }

    #endregion

    #region Subscriptions Management

    /// <summary>
    /// Obține toate abonamentele active
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllActiveSubscriptions(CancellationToken cancellationToken)
    {
        var subscriptions = await _subscriptionService.GetAllActiveSubscriptionsAsync(cancellationToken);
        return DynamicResultResponse(subscriptions);
    }

    /// <summary>
    /// Procesează abonamentele expirate (pentru background job)
    /// </summary>
    [HttpPost("process-expired")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ProcessExpiredSubscriptions(CancellationToken cancellationToken)
    {
        await _subscriptionService.ProcessExpiredSubscriptionsAsync(cancellationToken);
        return Ok(new { message = "Abonamentele expirate au fost procesate" });
    }

    #endregion
}
