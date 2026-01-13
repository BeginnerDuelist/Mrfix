using MrFix.Shared.Models.Tables;

namespace MrFix.Shared.Models.Dto.LogsDto;

public class LogDto
{
    public int LogId { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? LoggerName { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    // Exception Details
    public string? ExceptionMessage { get; set; }
    public string? ExceptionType { get; set; }
    public string? StackTrace { get; set; }

    // HTTP Details
    public string? HttpMethod { get; set; }
    public string? RequestPath { get; set; }
    public int? StatusCode { get; set; }
    public long? ResponseTimeMs { get; set; }

    // User Info
    public string? IpAddress { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }

    // Metadata
    public string? Environment { get; set; }
    public Guid? CorrelationId { get; set; }


    public LogDto(Log l)
    {
        LogId = l.LogId;
        Level = l.Level;
        Message = l.Message;
        LoggerName = l.LoggerName;
        CreatedAtUtc = l.CreatedAtUtc;
        ExceptionMessage = l.ExceptionMessage;
        ExceptionType = l.ExceptionType;
        StackTrace = l.StackTrace;
        HttpMethod = l.HttpMethod;
        RequestPath = l.RequestPath;
        StatusCode = l.StatusCode;
        ResponseTimeMs = l.ResponseTimeMs;
        IpAddress = l.IpAddress;
        UserId = l.UserId;
        Username = l.Username;
        Environment = l.Environment;
        CorrelationId = l.CorrelationId;
    }
}
