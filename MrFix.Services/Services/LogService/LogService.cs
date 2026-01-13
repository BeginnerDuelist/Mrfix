namespace MrFix.Services.Services.LogService;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using LogLevel = MrFix.Shared.Enums.LogLevel;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.LogsDto;
using MrFix.Shared.Models.Tables;
using Microsoft.Extensions.Logging;

public class LogService : ILogService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LogService> _logger;

    public LogService(ApplicationDbContext context, ILogger<LogService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PaginatedResponse<LogDto>> GetLogsAsync(LogFilterDto filter, CancellationToken cancellationToken)
    {
        IQueryable<Log> query = _context.Logs.AsNoTracking();

        query = _applyFilters(query, filter);

        int totalCount = await query.CountAsync(cancellationToken);

        query = _applySorting(query, filter);

        List<LogDto> logs = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(l => new LogDto(l))
            .ToListAsync(cancellationToken);

        PaginatedResponse<LogDto> response = new PaginatedResponse<LogDto>
        {
            Items = logs,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };

        return response;
    }

    private IQueryable<Log> _applyFilters(IQueryable<Log> query, LogFilterDto filter)
    {
        if (!string.IsNullOrEmpty(filter.Level))
        {
            query = query.Where(l => l.Level == filter.Level);
        }

        if (!string.IsNullOrEmpty(filter.LoggerName))
        {
            query = query.Where(l => l.LoggerName != null && l.LoggerName.Contains(filter.LoggerName));
        }

        if (!string.IsNullOrEmpty(filter.UserId))
        {
            query = query.Where(l => l.UserId == filter.UserId);
        }

        if (!string.IsNullOrEmpty(filter.Username))
        {
            query = query.Where(l => l.Username != null && l.Username.Contains(filter.Username));
        }

        if (!string.IsNullOrEmpty(filter.HttpMethod))
        {
            query = query.Where(l => l.HttpMethod == filter.HttpMethod);
        }

        if (!string.IsNullOrEmpty(filter.RequestPath))
        {
            query = query.Where(l => l.RequestPath != null && l.RequestPath.Contains(filter.RequestPath));
        }

        if (filter.MinStatusCode.HasValue)
        {
            query = query.Where(l => l.StatusCode >= filter.MinStatusCode.Value);
        }

        if (filter.MaxStatusCode.HasValue)
        {
            query = query.Where(l => l.StatusCode <= filter.MaxStatusCode.Value);
        }

        if (filter.StartDate.HasValue)
        {
            query = query.Where(l => l.CreatedAtUtc >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(l => l.CreatedAtUtc <= filter.EndDate.Value);
        }

        if (filter.CorrelationId.HasValue)
        {
            query = query.Where(l => l.CorrelationId == filter.CorrelationId.Value);
        }

        if (filter.HasException.HasValue)
        {
            query = filter.HasException.Value
                ? query.Where(l => l.ExceptionMessage != null)
                : query.Where(l => l.ExceptionMessage == null);
        }

        return query;
    }

    private IQueryable<Log> _applySorting(IQueryable<Log> query, LogFilterDto filter)
    {
        bool isAscending = Enum.TryParse(filter.SortDirection ?? nameof(SortDirection.Desc),
            ignoreCase: true, out SortDirection sortDir)
            && sortDir == SortDirection.Asc;

        LogSortBy sortBy = Enum.TryParse(filter.SortBy ?? nameof(LogSortBy.CreatedAtUtc),
            ignoreCase: true, out LogSortBy parsedSortBy)
            ? parsedSortBy
            : LogSortBy.CreatedAtUtc;

        query = sortBy switch
        {
            LogSortBy.Level => isAscending
                ? query.OrderBy(l => l.Level)
                : query.OrderByDescending(l => l.Level),
            LogSortBy.LoggerName => isAscending
                ? query.OrderBy(l => l.LoggerName)
                : query.OrderByDescending(l => l.LoggerName),
            LogSortBy.StatusCode => isAscending
                ? query.OrderBy(l => l.StatusCode)
                : query.OrderByDescending(l => l.StatusCode),
            LogSortBy.ResponseTimeMs => isAscending
                ? query.OrderBy(l => l.ResponseTimeMs)
                : query.OrderByDescending(l => l.ResponseTimeMs),
            _ => isAscending
                ? query.OrderBy(l => l.CreatedAtUtc)
                : query.OrderByDescending(l => l.CreatedAtUtc)
        };

        return query;
    }

    public async Task<(bool success, LogDetailsDto? data)> GetLogByIdAsync(int logId, CancellationToken cancellationToken)
    {
        Log? log = await _context.Logs
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LogId == logId, cancellationToken);

        if (log == null)
        {
            return (false, null);
        }

        return (true, new LogDetailsDto(log));
    }

    public async Task<LogCleanupResponseDto> DeleteOldLogsAsync(DateTime? beforeDate, CancellationToken cancellationToken)
    {
        DateTime? cutoffDate = beforeDate.HasValue
            ? DateTime.SpecifyKind(beforeDate.Value.Date, DateTimeKind.Utc)
            : null;

        IQueryable<Log> logsToDelete = _context.Logs
            .Where(l => l.CreatedAtUtc < cutoffDate);

        int count = await logsToDelete.ExecuteDeleteAsync(cancellationToken);

        _logger.LogInformation($"Deleted {count} logs before {cutoffDate:yyyy-MM-dd} UTC");

        LogCleanupResponseDto response = new LogCleanupResponseDto
        {
            Message = $"Successfully deleted {count} logs before {cutoffDate:yyyy-MM-dd} UTC.",
            DeletedCount = count
        };

        return response;
    }

    public async Task<LogCleanupResponseDto> DeleteAllLogsAsync(CancellationToken cancellationToken)
    {
        int count = await _context.Logs.ExecuteDeleteAsync(cancellationToken);

        _logger.LogInformation($"Deleted all {count} logs");

        LogCleanupResponseDto response = new LogCleanupResponseDto
        {
            Message = $"Successfully deleted all {count} logs.",
            DeletedCount = count
        };

        return response;
    }

    public async Task<LogStatsDto> GetLogStatsAsync(CancellationToken cancellationToken)
    {
        DateTime last24Hours = DateTime.UtcNow.AddHours(-24);

        IQueryable<Log> baseQuery = _context.Logs
            .Where(l => l.CreatedAtUtc >= last24Hours);

        int totalLogsLast24h = await baseQuery.CountAsync(cancellationToken);
        int errorsLast24h = await baseQuery
            .Where(l => l.Level == LogLevel.Error.ToString())
            .CountAsync(cancellationToken);
        int warningsLast24h = await baseQuery
            .Where(l => l.Level == LogLevel.Warning.ToString())
            .CountAsync(cancellationToken);

        LogStatsDto stats = new LogStatsDto
        {
            TotalLogsLast24h = totalLogsLast24h,
            ErrorsLast24h = errorsLast24h,
            WarningsLast24h = warningsLast24h
        };

        return stats;
    }
}
