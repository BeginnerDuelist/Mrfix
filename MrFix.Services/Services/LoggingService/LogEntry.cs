namespace MrFix.Services.Services.LoggingService;

public class LogEntry
{
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? LoggerName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime Timestamp { get; set; }
    
    public string? ExceptionMessage { get; set; }
    public string? ExceptionType { get; set; }
    public string? StackTrace { get; set; }
    public string? InnerException { get; set; }
    public string? ExceptionSource { get; set; }
    public Exception? OriginalException { get; set; }
    
    public string? HttpMethod { get; set; }
    public string? RequestPath { get; set; }
    public string? QueryString { get; set; }
    public string? RouteParameters { get; set; }
    public string? RequestBody { get; set; }
    public string? RequestHeaders { get; set; }
    
    public int? StatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public long? ResponseTimeMs { get; set; }
    
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }
    
    public Dictionary<string, object>? CustomData { get; set; }
    public string? CustomDataJson { get; set; }
    public string? Environment { get; set; }
    public string? MachineName { get; set; }
    public string? ApplicationName { get; set; }
    public Guid? CorrelationId { get; set; }
}
