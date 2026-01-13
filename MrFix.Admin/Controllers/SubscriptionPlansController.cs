using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.SubscriptionService;
using MrFix.Shared.Models.Dto.Subscription;

namespace MrFix.Admin.Controllers
{
    public class SubscriptionPlansController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionPlansController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Subscription Plans Management";
            
            var plans = await _subscriptionService.GetAllPlansForAdminAsync(cancellationToken);
            return View(plans);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Create Subscription Plan";
            return View("Edit", new SubscriptionPlanDto { IsActive = true, SortOrder = 0 });
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Edit Subscription Plan";
            
            var plan = await _subscriptionService.GetPlanByIdAsync(id, cancellationToken);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }
            
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SubscriptionPlanDto model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            int? planId = model.SubscriptionPlanId > 0 ? model.SubscriptionPlanId : null;
            var result = await _subscriptionService.CreateOrUpdatePlanAsync(planId, model, null, cancellationToken);

            if (result.success)
            {
                TempData["SuccessMessage"] = planId.HasValue 
                    ? "Plan updated successfully" 
                    : "Plan created successfully";
                return RedirectToAction(nameof(Index));
            }

            if (result.errors != null)
            {
                foreach (var error in result.errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
            }

            return View("Edit", model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _subscriptionService.DeletePlanAsync(id, cancellationToken);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Plan deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete plan";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id, CancellationToken cancellationToken)
        {
            var plan = await _subscriptionService.GetPlanByIdAsync(id, cancellationToken);
            if (plan == null)
            {
                return Json(new { success = false, message = "Plan not found" });
            }

            plan.IsActive = !plan.IsActive;
            var result = await _subscriptionService.CreateOrUpdatePlanAsync(id, plan, null, cancellationToken);

            if (result.success)
            {
                return Json(new { success = true, message = "Status updated successfully", isActive = plan.IsActive });
            }

            return Json(new { success = false, message = "Failed to update status" });
        }

        // View for managing all subscriptions
        public async Task<IActionResult> Subscriptions(CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Active Subscriptions";
            
            var subscriptions = await _subscriptionService.GetAllActiveSubscriptionsAsync(cancellationToken);
            return View(subscriptions);
        }
    }
}
