using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.CategoryService;
using MrFix.Services.Services.FAQService;
using MrFix.Services.Services.LocationService;
using MrFix.Shared.Models.Dto.Category;
using MrFix.Shared.Models.Dto.FAQ;
using MrFix.Shared.Models.Dto.Location;
using MrFix.Shared.Models.Dto.Common;

namespace MrFix.Admin.Controllers
{
    public class SystemSettingsController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IFaqService _faqService;
        private readonly ILocationService _locationService;

        public SystemSettingsController(
            ICategoryService categoryService, 
            IFaqService faqService,
            ILocationService locationService)
        {
            _categoryService = categoryService;
            _faqService = faqService;
            _locationService = locationService;
        }

        public async Task<IActionResult> Index(string tab = "categories", CancellationToken cancellationToken = default)
        {
            ViewData["Title"] = "System Settings";
            ViewData["ActiveTab"] = tab;
            
            // Load data based on active tab
            if (tab == "categories")
            {
                ViewBag.Categories = await _categoryService.GetAllCategoriesForAdminAsync(cancellationToken);
            }
            else if (tab == "faq")
            {
                ViewBag.FAQs = await _faqService.GetAllFaqsAsync(cancellationToken);
            }
            else if (tab == "locations")
            {
                var districts = await _locationService.GetDistrictsAsync(new PaginatedRequest { Page = 1, PageSize = 100 }, cancellationToken);
                ViewBag.Districts = districts.Items;
            }
            
            return View();
        }

        #region Categories

        [HttpPost]
        public async Task<IActionResult> UpsertCategory([FromBody] GetCategoryDto dto, CancellationToken cancellationToken)
        {
            var categoryId = dto.CategoryId > 0 ? dto.CategoryId : (int?)null;
            var categoryDto = new CategoryDto
            {
                NameRo = dto.NameRo,
                NameRu = dto.NameRu,
                DescriptionRo = dto.DescriptionRo,
                DescriptionRu = dto.DescriptionRu,
                Icon = dto.Icon,
                SortOrder = dto.SortOrder,
                IsActive = dto.IsActive
            };
            var result = await _categoryService.TryUpsertCategoryAsync(categoryId, categoryDto, null, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, data = result.data, message = "Category saved successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int categoryId, CancellationToken cancellationToken)
        {
            var result = await _categoryService.TryDeleteCategoryAsync(categoryId, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, message = "Category deleted successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        #endregion

        #region FAQs

        [HttpPost]
        public async Task<IActionResult> UpsertFAQ([FromBody] UpsertFaqDto dto, int? faqId, CancellationToken cancellationToken)
        {
            var result = await _faqService.UpsertFaqAsync(faqId, dto, null, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, data = result.data, message = "FAQ saved successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFAQ(int faqId, CancellationToken cancellationToken)
        {
            var result = await _faqService.TryDeleteFaqAsync(faqId, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, message = "FAQ deleted successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        #endregion

        #region Locations

        [HttpPost]
        public async Task<IActionResult> UpsertDistrict([FromBody] UpsertDistrictDto dto, int? districtId, CancellationToken cancellationToken)
        {
            var result = await _locationService.TryUpsertDistrictAsync(districtId, dto, null, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, data = result.data, message = "District saved successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDistrict(int districtId, CancellationToken cancellationToken)
        {
            var result = await _locationService.TryDeleteDistrictAsync(districtId, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, message = "District deleted successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        [HttpGet]
        public async Task<IActionResult> GetLocalities(int districtId, CancellationToken cancellationToken)
        {
            var localities = await _locationService.GetLocalitiesAsync(districtId, new PaginatedRequest { Page = 1, PageSize = 100 }, cancellationToken);
            return Json(new { success = true, data = localities.Items });
        }

        [HttpPost]
        public async Task<IActionResult> UpsertLocality([FromBody] UpsertLocalityDto dto, int? localityId, CancellationToken cancellationToken)
        {
            var result = await _locationService.TryUpsertLocalityAsync(localityId, dto, null, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, data = result.data, message = "Locality saved successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLocality(int localityId, CancellationToken cancellationToken)
        {
            var result = await _locationService.TryDeleteLocalityAsync(localityId, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, message = "Locality deleted successfully" });
            }
            
            return Json(new { success = false, errors = result.errors });
        }

        #endregion
    }
}
