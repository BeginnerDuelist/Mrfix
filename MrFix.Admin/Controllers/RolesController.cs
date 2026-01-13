using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.RoleService;
using MrFix.Services.Services.PermissionService;
using MrFix.Shared.Models.Dto.Role;
using MrFix.Admin.Models;

namespace MrFix.Admin.Controllers
{
    public class RolesController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly IPermissionService _permissionService;

        public RolesController(IRoleService roleService, IPermissionService permissionService)
        {
            _roleService = roleService;
            _permissionService = permissionService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Roles Management";
            
            var roles = await _roleService.GetAllRolesWithPermissionsAsync(cancellationToken);
            return View(roles);
        }

        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Create Role";
            
            var permissions = await _permissionService.GetAllPermissionsAsync(cancellationToken);
            ViewBag.Permissions = permissions;
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var permissions = await _permissionService.GetAllPermissionsAsync(cancellationToken);
                ViewBag.Permissions = permissions;
                return View(model);
            }

            var dto = new UpsertRoleDto
            {
                Name = model.Name,
                Description = model.Description,
                PermissionIds = model.SelectedPermissionIds ?? new List<int>()
            };

            var result = await _roleService.UpsertRoleAsync(null, dto, null, cancellationToken);
            
            if (result.success)
            {
                TempData["SuccessMessage"] = "Role created successfully";
                return RedirectToAction(nameof(Index));
            }
            
            if (result.errors != null)
            {
                foreach (var error in result.errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
            }
            
            var permissionsForView = await _permissionService.GetAllPermissionsAsync(cancellationToken);
            ViewBag.Permissions = permissionsForView;
            return View(model);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ViewData["Title"] = "Edit Role";
            
            var roles = await _roleService.GetAllRolesWithPermissionsAsync(cancellationToken);
            var role = roles.FirstOrDefault(r => r.RoleId == id);
            
            if (role == null)
            {
                return NotFound();
            }
            
            var permissions = await _permissionService.GetAllPermissionsAsync(cancellationToken);
            ViewBag.Permissions = permissions;
            
            var model = new EditRoleViewModel
            {
                RoleId = role.RoleId,
                Name = role.Name,
                Description = role.Description,
                SelectedPermissionIds = role.Permissions.Select(p => p.PermissionId).ToList()
            };
            
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditRoleViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var permissions = await _permissionService.GetAllPermissionsAsync(cancellationToken);
                ViewBag.Permissions = permissions;
                return View(model);
            }

            var dto = new UpsertRoleDto
            {
                Name = model.Name,
                Description = model.Description,
                PermissionIds = model.SelectedPermissionIds ?? new List<int>()
            };

            var result = await _roleService.UpsertRoleAsync(model.RoleId, dto, null, cancellationToken);
            
            if (result.success)
            {
                TempData["SuccessMessage"] = "Role updated successfully";
                return RedirectToAction(nameof(Index));
            }
            
            if (result.errors != null)
            {
                foreach (var error in result.errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
            }
            
            var permissionsForView = await _permissionService.GetAllPermissionsAsync(cancellationToken);
            ViewBag.Permissions = permissionsForView;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int roleId, bool isActive, CancellationToken cancellationToken)
        {
            var result = await _roleService.UpdateRoleStatusAsync(roleId, isActive, null, cancellationToken);
            
            if (result.success)
            {
                return Json(new { success = true, message = "Role status updated successfully" });
            }
            
            return Json(new { success = false, message = "Failed to update role status", errors = result.errors });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int roleId, CancellationToken cancellationToken)
        {
            var result = await _roleService.DeleteRoleAsync(roleId, cancellationToken);
            
            if (result.success)
            {
                TempData["SuccessMessage"] = "Role deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete role";
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}
