namespace MrFix.Shared.Models.Dto.LogsDto;

public class LogCleanupResponseDto
{
    public string Message { get; set; } = string.Empty;
    public int DeletedCount { get; set; }
}
