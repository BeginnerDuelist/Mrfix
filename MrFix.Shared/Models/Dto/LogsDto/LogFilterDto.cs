namespace MrFix.Shared.Models.Dto.LogsDto;

public class LogFilterDto
{
    public string? Level { get; set; }
    public string? LoggerName { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }
    public string? HttpMethod { get; set; }
    public string? RequestPath { get; set; }
    public int? MinStatusCode { get; set; }
    public int? MaxStatusCode { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? CorrelationId { get; set; }
    public bool? HasException { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }
}
