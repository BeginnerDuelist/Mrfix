namespace MrFix.Services.Services.LoggingService;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MrFix.Repositories_.Data;
using MrFix.Shared.Models.Tables;
using System.Text.Json;

public class DatabaseLoggerBackgroundService : BackgroundService
{
    private readonly LogQueue _logQueue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DatabaseLoggerBackgroundService> _logger;

    public DatabaseLoggerBackgroundService(
        LogQueue logQueue,
        IServiceProvider serviceProvider,
        ILogger<DatabaseLoggerBackgroundService> logger)
    {
        _logQueue = logQueue;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DatabaseLoggerBackgroundService started");
        Console.WriteLine("[DatabaseLogger] Background service started and waiting for logs...");

        try
        {
            await foreach (LogEntry logEntry in _logQueue.DequeueAllAsync(stoppingToken))
            {
                Console.WriteLine($"[DatabaseLogger] Received log entry: Level={logEntry.Level}, Message={logEntry.Message?.Substring(0, Math.Min(50, logEntry.Message?.Length ?? 0))}...");
                
                try
                {
                    await WriteLogToDatabase(logEntry, stoppingToken);
                    Console.WriteLine($"[DatabaseLogger] Successfully saved log to database");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to write log to database. Log Level: {Level}, Message: {Message}", 
                        logEntry.Level, logEntry.Message);
                    Console.WriteLine($"[ERROR] Failed to write log to database: {ex.Message}");
                    Console.WriteLine($"[ERROR] Exception type: {ex.GetType().Name}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                    }
                    Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DatabaseLoggerBackgroundService encountered a fatal error");
            Console.WriteLine($"[FATAL ERROR] DatabaseLoggerBackgroundService: {ex.Message}");
            throw;
        }

        _logger.LogInformation("DatabaseLoggerBackgroundService stopped");
        Console.WriteLine("[DatabaseLogger] Background service stopped");
    }

    private async Task WriteLogToDatabase(LogEntry logEntry, CancellationToken cancellationToken)
    {
        using (IServiceScope scope = _serviceProvider.CreateScope())
        {
            ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            string? customDataJson = null;
            if (logEntry.CustomData != null && logEntry.CustomData.Count > 0)
            {
                try
                {
                    customDataJson = JsonSerializer.Serialize(logEntry.CustomData);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[WARNING] Failed to serialize CustomData: {ex.Message}");
                }
            }
            else if (!string.IsNullOrEmpty(logEntry.CustomDataJson))
            {
                customDataJson = logEntry.CustomDataJson;
            }

            Log log = new Log
            {
                Level = logEntry.Level,
                Message = logEntry.Message ?? string.Empty,
                LoggerName = logEntry.LoggerName,
                CreatedAtUtc = logEntry.CreatedAt,
                Timestamp = logEntry.Timestamp,
                
                ExceptionMessage = logEntry.ExceptionMessage?.Length > 2000 
                    ? logEntry.ExceptionMessage.Substring(0, 2000) 
                    : logEntry.ExceptionMessage,
                ExceptionType = logEntry.ExceptionType?.Length > 500 
                    ? logEntry.ExceptionType.Substring(0, 500) 
                    : logEntry.ExceptionType,
                StackTrace = logEntry.StackTrace,
                InnerException = logEntry.InnerException?.Length > 4000 
                    ? logEntry.InnerException.Substring(0, 4000) 
                    : logEntry.InnerException,
                ExceptionSource = logEntry.ExceptionSource?.Length > 500 
                    ? logEntry.ExceptionSource.Substring(0, 500) 
                    : logEntry.ExceptionSource,
                
                HttpMethod = logEntry.HttpMethod,
                RequestPath = logEntry.RequestPath,
                QueryString = logEntry.QueryString,
                RouteParameters = logEntry.RouteParameters,
                RequestBody = logEntry.RequestBody?.Length > 4000 
                    ? logEntry.RequestBody.Substring(0, 4000) 
                    : logEntry.RequestBody,
                RequestHeaders = logEntry.RequestHeaders?.Length > 4000 
                    ? logEntry.RequestHeaders.Substring(0, 4000) 
                    : logEntry.RequestHeaders,
                
                StatusCode = logEntry.StatusCode,
                ResponseBody = logEntry.ResponseBody?.Length > 4000 
                    ? logEntry.ResponseBody.Substring(0, 4000) 
                    : logEntry.ResponseBody,
                ResponseTimeMs = logEntry.ResponseTimeMs,
                
                IpAddress = logEntry.IpAddress,
                UserAgent = logEntry.UserAgent,
                UserId = logEntry.UserId,
                Username = logEntry.Username,
                
                CustomData = customDataJson,
                Environment = logEntry.Environment,
                MachineName = logEntry.MachineName,
                ApplicationName = logEntry.ApplicationName,
                CorrelationId = logEntry.CorrelationId
            };

            dbContext.Logs.Add(log);
            int saved = await dbContext.SaveChangesAsync(cancellationToken);
            
            if (saved > 0)
            {
                _logger.LogDebug("Successfully saved log to database. LogId: {LogId}, Level: {Level}", 
                    log.LogId, log.Level);
            }
        }
    }
}
