namespace MrFix.Services.Services.LogService;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.LogsDto;

public interface ILogService
{
    Task<PaginatedResponse<LogDto>> GetLogsAsync(LogFilterDto filter, CancellationToken cancellationToken);
    Task<(bool success, LogDetailsDto? data)> GetLogByIdAsync(int logId, CancellationToken cancellationToken);
    Task<LogCleanupResponseDto> DeleteOldLogsAsync(DateTime? beforeDate, CancellationToken cancellationToken);
    Task<LogCleanupResponseDto> DeleteAllLogsAsync(CancellationToken cancellationToken);
    Task<LogStatsDto> GetLogStatsAsync(CancellationToken cancellationToken);
}
