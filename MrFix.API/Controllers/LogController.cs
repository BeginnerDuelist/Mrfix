namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.LogsDto;
using MrFix.Services.Services.LogService;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin + "," + RoleNames.Manager)]
public class LogController : BaseController
{
    private readonly ILogService _logService;

    public LogController(ILogService logService)
    {
        _logService = logService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<LogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetLogs(
        [FromQuery] LogFilterDto filter,
        CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _logService.GetLogsAsync(filter, cancellationToken));
    }

    [HttpGet("{logId}")]
    [ProducesResponseType(typeof(LogDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetLogById(int logId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _logService.GetLogByIdAsync(logId, cancellationToken));
    }

    [HttpDelete("cleanup")]
    [ProducesResponseType(typeof(LogCleanupResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteOldLogs(
        [FromQuery] DateTime? beforeDate,
        CancellationToken cancellationToken = default)
    {
        return DynamicResultResponse(await _logService.DeleteOldLogsAsync(beforeDate, cancellationToken));
    }

    [HttpDelete("all")]
    [ProducesResponseType(typeof(LogCleanupResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteAllLogs(CancellationToken cancellationToken = default)
    {
        return DynamicResultResponse(await _logService.DeleteAllLogsAsync(cancellationToken));
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(LogStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetLogStats(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _logService.GetLogStatsAsync(cancellationToken));
    }
}
