namespace MrFix.Shared.Models.Dto.LogsDto;

public class LogStatsDto
{
    public int TotalLogsLast24h { get; set; }
    public int ErrorsLast24h { get; set; }
    public int WarningsLast24h { get; set; }
}
