namespace MrFix.Shared.Models.Dto.Common;

public class PaginatedRequest
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public string? Search { get; set; }
}

