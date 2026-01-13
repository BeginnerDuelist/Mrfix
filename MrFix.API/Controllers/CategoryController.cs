namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Category;
using MrFix.Services.Services.CategoryService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoryController(ICategoryService categoryService, IUserContextService userContextService) : BaseController
{
    private readonly ICategoryService _categoryService = categoryService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<GetCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCategories(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _categoryService.GetAllCategoriesAsync(cancellationToken));
    }

    [HttpGet("{categoryId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategoryById(int categoryId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _categoryService.GetCategoryByIdAsync(categoryId, cancellationToken));
    }

    [HttpPost]
    [HttpPut("{categoryId:int}")]
    //[Authorize(Roles = RoleNames.Admin + "," + RoleNames.Manager)]
    [Authorize]
    [ProducesResponseType(typeof(GetCategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertCategory(int? categoryId, [FromBody] CategoryDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _categoryService.TryUpsertCategoryAsync(categoryId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("{categoryId:int}")]
    //[Authorize(Roles = RoleNames.Admin)]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteCategory(int categoryId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _categoryService.TryDeleteCategoryAsync(categoryId, cancellationToken));
    }

    [HttpGet("admin")]
    //[Authorize(Roles = RoleNames.Admin + "," + RoleNames.Manager)]
    [Authorize]
    [ProducesResponseType(typeof(List<GetCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCategoriesForAdmin(CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _categoryService.GetAllCategoriesForAdminAsync(cancellationToken));
    }
}
