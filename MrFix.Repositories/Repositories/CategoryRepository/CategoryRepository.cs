namespace MrFix.Repositories_.Repositories.CategoryRepository;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MrFix.Repositories_.Data;
using MrFix.Repositories_.Repositories;
using MrFix.Shared.Models.Dto.Category;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;
using MrFix.Shared.Utils;

public class CategoryRepository(ApplicationDbContext dbContext, ICacheService cache) : BaseRepository(cache), ICategoryRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private const string CategoriesCacheKey = "Categories_All";

    private async Task<List<Category>> _retrieveCategoriesAsync(CancellationToken cancellationToken)
    {
        // Return all active categories - no parent/subcategory concept anymore
        // No need to include User navigation properties for public API
        return await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.NameRo)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken)
    {
        return GetCachedOrAddAsync(CategoriesCacheKey, () => _retrieveCategoriesAsync(cancellationToken));
    }

    public async Task<List<(Category category, string? lastUpdatedBy)>> GetAllForAdminAsync(CancellationToken cancellationToken)
    {
        // Get all categories with user information
        var categories = await _dbContext.Categories
            .AsNoTracking()
            .Include(c => c.UpdatedByUser)
            .Include(c => c.CreatedByUser)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.NameRo)
            .ToListAsync(cancellationToken);

        // Map to tuple with last updated by name
        return categories
            .Select(c => (
                category: c,
                lastUpdatedBy: c.UpdatedByUser?.FullName ?? c.CreatedByUser?.FullName
            ))
            .ToList();
    }

    public async Task<Category?> GetByIdAsync(int? categoryId, CancellationToken cancellationToken)
    {
        return (await GetAllAsync(cancellationToken))
            .FirstOrDefault(c => c.CategoryId == categoryId.Value);
    }

    private async Task<Category> _addCategoryInternalAsync(CategoryDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        Category category = new Category(dto, null, currentUserId);
        EntityEntry<Category> categoryEntry = await _dbContext.Categories.AddAsync(category, cancellationToken);
        return categoryEntry.Entity;
    }

    private async Task<Category?> _updateCategoryInternalAsync(int categoryId, CategoryDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Categories
            .Where(c => c.CategoryId == categoryId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.NameRo, dto.NameRo)
                .SetProperty(c => c.NameRu, dto.NameRu)
                .SetProperty(c => c.DescriptionRo, dto.DescriptionRo)
                .SetProperty(c => c.DescriptionRu, dto.DescriptionRu)
                .SetProperty(c => c.Icon, dto.Icon)
                .SetProperty(c => c.SortOrder, dto.SortOrder)
                .SetProperty(c => c.IsActive, dto.IsActive)
                .SetProperty(c => c.UpdatedBy, currentUserId)
                .SetProperty(c => c.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (rowsAffected == 0)
        {
            return null;
        }

        return await GetByIdAsync(categoryId, cancellationToken);
    }

    private async Task<bool> _deleteCategoryInternalAsync(int categoryId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Categories
            .Where(c => c.CategoryId == categoryId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<Category> AddCategoryAsync(CategoryDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _addCategoryInternalAsync(dto, currentUserId, cancellationToken),
            CategoriesCacheKey);
    }

    public async Task<Category?> UpdateCategoryAsync(int categoryId, CategoryDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _updateCategoryInternalAsync(categoryId, dto, currentUserId, cancellationToken),
            CategoriesCacheKey);
    }

    public Task<bool> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken)
    {
        return TryDeleteAndClearCacheAsync(
            () => _deleteCategoryInternalAsync(categoryId, cancellationToken),
            CategoriesCacheKey);
    }
}
