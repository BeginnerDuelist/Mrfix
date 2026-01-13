namespace MrFix.Services.Services.CategoryService;

using MrFix.Shared.Models.Dto.Category;

public interface ICategoryService
{
    Task<List<GetCategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken);
    Task<List<GetCategoryDto>> GetAllCategoriesForAdminAsync(CancellationToken cancellationToken);
    Task<GetCategoryDto?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken);
    Task<(bool success, GetCategoryDto? data, Dictionary<string, string>? errors)> TryUpsertCategoryAsync(
        int? categoryId, CategoryDto request, int? currentUserId, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteCategoryAsync(int categoryId, CancellationToken cancellationToken);
}
