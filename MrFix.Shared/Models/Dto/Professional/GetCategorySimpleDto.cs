namespace MrFix.Shared.Models.Dto.Professional;

public class GetCategorySimpleDto
{
    public int CategoryId { get; set; }
    public string NameRo { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string? Icon { get; set; }
}

