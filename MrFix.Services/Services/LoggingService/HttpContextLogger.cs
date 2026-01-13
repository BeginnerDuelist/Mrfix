namespace MrFix.Services.Services.LoggingService;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

public class HttpContextLogger : ILogger
{
    private readonly LogQueue _logQueue;
    private readonly string _categoryName;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;

    public HttpContextLogger(
        LogQueue logQueue,
        string categoryName,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _logQueue = logQueue;
        _categoryName = categoryName;
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel >= LogLevel.Information;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        DateTime now = DateTime.UtcNow;
        HttpContext? httpContext = _httpContextAccessor.HttpContext;

        LogEntry logEntry = new LogEntry
        {
            Level = logLevel.ToString(),
            Message = formatter(state, exception),
            LoggerName = _categoryName,
            CreatedAt = now,
            Timestamp = now,
            Environment = _configuration["ASPNETCORE_ENVIRONMENT"],
            MachineName = Environment.MachineName,
            ApplicationName = _configuration["ApplicationName"] ?? "MrFixBackend"
        };

        if (httpContext != null)
        {
            if (!httpContext.Items.ContainsKey("CorrelationId"))
            {
                httpContext.Items["CorrelationId"] = Guid.NewGuid();
            }
            logEntry.CorrelationId = (Guid?)httpContext.Items["CorrelationId"];
        }
        else
        {
            logEntry.CorrelationId = Guid.NewGuid();
        }

        if (exception != null)
        {
            logEntry.ExceptionMessage = exception.Message;
            logEntry.ExceptionType = exception.GetType().FullName;
            logEntry.StackTrace = exception.StackTrace;
            logEntry.ExceptionSource = exception.Source;
            logEntry.OriginalException = exception;

            if (exception.InnerException != null)
            {
                logEntry.InnerException = FormatInnerException(exception.InnerException);
            }
        }

        if (httpContext != null)
        {
            logEntry.HttpMethod = httpContext.Request.Method;
            logEntry.RequestPath = httpContext.Request.Path.ToString();
            logEntry.QueryString = httpContext.Request.QueryString.ToString();
            logEntry.IpAddress = httpContext.Connection.RemoteIpAddress?.ToString();
            logEntry.UserAgent = httpContext.Request.Headers["User-Agent"].ToString();
            logEntry.StatusCode = httpContext.Response.StatusCode;

            if (httpContext.User?.Identity?.IsAuthenticated == true)
            {
                Claim? subClaim = httpContext.User.FindFirst("sub");
                Claim? nameIdentifierClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
                logEntry.UserId = subClaim?.Value ?? nameIdentifierClaim?.Value;
                logEntry.Username = httpContext.User.Identity.Name;
            }

            if (httpContext.Request.RouteValues != null && httpContext.Request.RouteValues.Count > 0)
            {
                try
                {
                    logEntry.RouteParameters = JsonSerializer.Serialize(httpContext.Request.RouteValues);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[WARNING] Failed to serialize route parameters: {ex.Message}");
                }
            }

            logEntry.RequestHeaders = SanitizeHeaders(httpContext);

            if (httpContext.Items.ContainsKey("RequestBody"))
            {
                logEntry.RequestBody = httpContext.Items["RequestBody"]?.ToString();
            }

            if (httpContext.Items.ContainsKey("ResponseBody"))
            {
                logEntry.ResponseBody = httpContext.Items["ResponseBody"]?.ToString();
            }

            if (httpContext.Items.ContainsKey("ResponseTimeMs"))
            {
                logEntry.ResponseTimeMs = (long?)httpContext.Items["ResponseTimeMs"];
            }

            if (httpContext.Items.ContainsKey("CustomLogData"))
            {
                logEntry.CustomData = httpContext.Items["CustomLogData"] as Dictionary<string, object>;
            }
        }

        _ = Task.Run(async () =>
        {
            try
            {
                await _logQueue.EnqueueAsync(logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to enqueue log: {ex.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
            }
        });
    }

    private string FormatInnerException(Exception innerException)
    {
        StringBuilder sb = new StringBuilder();
        Exception? currentException = innerException;
        int depth = 0;

        while (currentException != null && depth < 10)
        {
            if (depth > 0)
            {
                sb.AppendLine("\n--- Inner Exception ---");
            }

            sb.AppendLine($"Type: {currentException.GetType().FullName}");
            sb.AppendLine($"Message: {currentException.Message}");

            if (!string.IsNullOrEmpty(currentException.StackTrace))
            {
                sb.AppendLine($"Stack Trace:\n{currentException.StackTrace}");
            }

            currentException = currentException.InnerException;
            depth++;
        }

        return sb.ToString();
    }

    private string SanitizeHeaders(HttpContext httpContext)
    {
        Dictionary<string, string> headers = new Dictionary<string, string>();

        foreach (KeyValuePair<string, StringValues> header in httpContext.Request.Headers)
        {
            string value = header.Value.ToString();

            if (header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
            {
                value = value.Contains(" ")
                    ? $"{value.Split(' ')[0]} ***REDACTED***"
                    : "***REDACTED***";
            }
            else if (header.Key.Equals("Cookie", StringComparison.OrdinalIgnoreCase))
            {
                string[] cookies = value.Split(';')
                    .Select(c => c.Trim().Split('=')[0] + "=***")
                    .ToArray();
                value = string.Join("; ", cookies);
            }
            else if (header.Key.Equals("X-API-Key", StringComparison.OrdinalIgnoreCase) ||
                     header.Key.Equals("Api-Key", StringComparison.OrdinalIgnoreCase))
            {
                value = value.Length > 4
                    ? $"{value.Substring(0, 4)}...***REDACTED***"
                    : "***REDACTED***";
            }

            headers[header.Key] = value;
        }

        try
        {
            return JsonSerializer.Serialize(headers);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARNING] Failed to serialize headers: {ex.Message}");
            return "{}";
        }
    }
}
