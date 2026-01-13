using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.UserService;

namespace MrFix.Admin.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Users Management";
            
            var users = await _userService.GetAllUsersAsync(cancellationToken);
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int userId, bool isActive, CancellationToken cancellationToken)
        {
            var result = await _userService.UpdateUserStatusAsync(userId, isActive, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, message = "User status updated successfully" });
            }
            
            return Json(new { success = false, message = "Failed to update user status", errors = result.errors });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int userId, CancellationToken cancellationToken)
        {
            var result = await _userService.DeleteUserAsync(userId, cancellationToken);
            
            if (result.success)
            {
                TempData["SuccessMessage"] = "User deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            
            TempData["ErrorMessage"] = "Failed to delete user";
            return RedirectToAction(nameof(Index));
        }
    }
}
