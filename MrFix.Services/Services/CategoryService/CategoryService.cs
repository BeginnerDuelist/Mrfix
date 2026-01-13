namespace MrFix.Services.Services.CategoryService;

using MrFix.Shared.Constants;
using MrFix.Repositories_.Repositories.CategoryRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using MrFix.Shared.Models.Dto.Category;
using MrFix.Shared.Models.Tables;
using Microsoft.Extensions.Logging;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<List<GetCategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken)
    {
        return (await _categoryRepository.GetAllAsync(cancellationToken))
            .Select(x => new GetCategoryDto(x))
            .ToList();
    }


    public async Task<List<GetCategoryDto>> GetAllCategoriesForAdminAsync(CancellationToken cancellationToken)
    {
        return (await _categoryRepository.GetAllForAdminAsync(cancellationToken))
            .Select(x => new GetCategoryDto(x.category, x.lastUpdatedBy))
            .ToList();
    }

    public async Task<GetCategoryDto?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken)
    {
        Category? category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        return category != null ? new GetCategoryDto(category) : null;
    }

    public async Task<(bool success, GetCategoryDto? data, Dictionary<string, string>? errors)> TryUpsertCategoryAsync(
        int? categoryId, CategoryDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            Category? result = categoryId != null
                ? await _categoryRepository.UpdateCategoryAsync(categoryId.Value, request, currentUserId, cancellationToken)
                : await _categoryRepository.AddCategoryAsync(request, currentUserId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, new GetCategoryDto(result!), null);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error upserting category {CategoryId}", categoryId);
            errors.Add(nameof(request.NameRo), ErrorCodes.Category.SaveFailed);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteCategoryAsync(int categoryId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            if (!await _categoryRepository.DeleteCategoryAsync(categoryId, cancellationToken))
            {
                errors.Add(nameof(categoryId), ErrorCodes.Category.DeleteFailed);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting category {CategoryId}", categoryId);
            errors.Add(nameof(categoryId), ErrorCodes.Category.DeleteFailed);
            return (false, errors);
        }
    }
}
