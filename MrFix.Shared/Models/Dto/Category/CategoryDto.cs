namespace MrFix.Shared.Models.Dto.Category;

public class CategoryDto
{
    public string NameRo { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string? DescriptionRo { get; set; }
    public string? DescriptionRu { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}
