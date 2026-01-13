namespace MrFix.Repositories_.Repositories.CategoryRepository;

using MrFix.Shared.Models.Dto.Category;
using MrFix.Shared.Models.Tables;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(CancellationToken cancellationToken);
    Task<List<(Category category, string? lastUpdatedBy)>> GetAllForAdminAsync(CancellationToken cancellationToken);
    Task<Category?> GetByIdAsync(int? categoryId, CancellationToken cancellationToken);
    Task<Category> AddCategoryAsync(CategoryDto dto, int? currentUserId, CancellationToken cancellationToken);
    Task<Category?> UpdateCategoryAsync(int categoryId, CategoryDto dto, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken);
}
