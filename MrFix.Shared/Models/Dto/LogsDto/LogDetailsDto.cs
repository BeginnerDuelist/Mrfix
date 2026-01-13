using MrFix.Shared.Models.Tables;

namespace MrFix.Shared.Models.Dto.LogsDto;

public class LogDetailsDto
{
    public int LogId { get; set; }

    // Basic Information
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? LoggerName { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime Timestamp { get; set; }

    // Exception Details
    public string? ExceptionMessage { get; set; }
    public string? ExceptionType { get; set; }
    public string? StackTrace { get; set; }
    public string? InnerException { get; set; }
    public string? ExceptionSource { get; set; }

    // HTTP Request Details
    public string? HttpMethod { get; set; }
    public string? RequestPath { get; set; }
    public string? QueryString { get; set; }
    public string? RouteParameters { get; set; }
    public string? RequestBody { get; set; }
    public string? RequestHeaders { get; set; }

    // HTTP Response Details
    public int? StatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public long? ResponseTimeMs { get; set; }

    // User/Client Info
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }

    // Custom Fields
    public string? CustomData { get; set; }
    public string? Environment { get; set; }
    public string? MachineName { get; set; }
    public string? ApplicationName { get; set; }
    public Guid? CorrelationId { get; set; }

    public LogDetailsDto(Log log)
    {
        LogId = log.LogId;
        Level = log.Level;
        Message = log.Message;
        LoggerName = log.LoggerName;
        CreatedAtUtc = log.CreatedAtUtc;
        Timestamp = log.Timestamp;
        ExceptionMessage = log.ExceptionMessage;
        ExceptionType = log.ExceptionType;
        StackTrace = log.StackTrace;
        InnerException = log.InnerException;
        ExceptionSource = log.ExceptionSource;
        HttpMethod = log.HttpMethod;
        RequestPath = log.RequestPath;
        QueryString = log.QueryString;
        RouteParameters = log.RouteParameters;
        RequestBody = log.RequestBody;
        RequestHeaders = log.RequestHeaders;
        StatusCode = log.StatusCode;
        ResponseBody = log.ResponseBody;
        ResponseTimeMs = log.ResponseTimeMs;
        IpAddress = log.IpAddress;
        UserAgent = log.UserAgent;
        UserId = log.UserId;
        Username = log.Username;
        CustomData = log.CustomData;
        Environment = log.Environment;
        MachineName = log.MachineName;
        ApplicationName = log.ApplicationName;
        CorrelationId = log.CorrelationId;
    }
}
