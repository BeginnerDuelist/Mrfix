namespace MrFix.Shared.Models.Dto.Category;

using MrFix.Shared.Models.Tables;

public class GetCategoryDto : CategoryDto
{
    public int CategoryId { get; set; }
    public string? LastUpdatedBy { get; set; }
    public DateTime LastUpdatedAtUtc { get; set; }

    public GetCategoryDto(Category category)
    {
        CategoryId = category.CategoryId;
        NameRo = category.NameRo;
        NameRu = category.NameRu;
        DescriptionRo = category.DescriptionRo;
        DescriptionRu = category.DescriptionRu;
        Icon = category.Icon;
        SortOrder = category.SortOrder;
        IsActive = category.IsActive;
        LastUpdatedBy = category.UpdatedByUser?.FullName ?? category.CreatedByUser?.FullName;
        LastUpdatedAtUtc = category.UpdatedAtUtc ?? category.CreatedAtUtc;
    }

    public GetCategoryDto(Category category, string? lastUpdatedBy)
    {
        CategoryId = category.CategoryId;
        NameRo = category.NameRo;
        NameRu = category.NameRu;
        DescriptionRo = category.DescriptionRo;
        DescriptionRu = category.DescriptionRu;
        Icon = category.Icon;
        SortOrder = category.SortOrder;
        IsActive = category.IsActive;
        LastUpdatedBy = lastUpdatedBy;
        LastUpdatedAtUtc = category.UpdatedAtUtc ?? category.CreatedAtUtc;
    }

    public GetCategoryDto()
    {
    }
}
