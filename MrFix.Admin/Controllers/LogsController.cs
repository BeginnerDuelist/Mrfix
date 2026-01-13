using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.LogService;
using MrFix.Shared.Models.Dto.LogsDto;

namespace MrFix.Admin.Controllers
{
    public class LogsController : Controller
    {
        private readonly ILogService _logService;

        public LogsController(ILogService logService)
        {
            _logService = logService;
        }

        public async Task<IActionResult> Index(
            string? level = null, 
            string? httpMethod = null,
            string? requestPath = null,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            ViewData["Title"] = "System Logs";

            var filter = new LogFilterDto
            {
                Level = level,
                HttpMethod = httpMethod,
                RequestPath = requestPath,
                Page = page,
                PageSize = pageSize
            };

            var logs = await _logService.GetLogsAsync(filter, cancellationToken);
            var stats = await _logService.GetLogStatsAsync(cancellationToken);

            ViewBag.Stats = stats;
            ViewBag.CurrentFilter = filter;
            
            return View(logs);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var result = await _logService.GetLogByIdAsync(id, cancellationToken);
            
            if (result.success && result.data != null)
            {
                return Json(new { success = true, data = result.data });
            }
            
            return Json(new { success = false, message = "Log not found" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOld(DateTime? beforeDate, CancellationToken cancellationToken)
        {
            var result = await _logService.DeleteOldLogsAsync(beforeDate, cancellationToken);
            
            TempData["SuccessMessage"] = $"Deleted {result.DeletedCount} log entries";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAll(CancellationToken cancellationToken)
        {
            var result = await _logService.DeleteAllLogsAsync(cancellationToken);
            
            TempData["SuccessMessage"] = $"Deleted all {result.DeletedCount} log entries";
            return RedirectToAction(nameof(Index));
        }
    }
}
