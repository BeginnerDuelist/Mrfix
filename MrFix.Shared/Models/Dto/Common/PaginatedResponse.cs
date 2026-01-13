namespace MrFix.Shared.Models.Dto.Common;

using System.Text.Json.Serialization;

public class PaginatedResponse<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; } = new List<T>();
    
    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }
    
    [JsonPropertyName("page")]
    public int Page { get; set; }
    
    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }
    
    [JsonPropertyName("totalPages")]
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    
    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage => Page < TotalPages;
    
    [JsonPropertyName("hasPreviousPage")]
    public bool HasPreviousPage => Page > 1;
}

