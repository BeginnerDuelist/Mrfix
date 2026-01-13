using System.ComponentModel.DataAnnotations;

namespace MrFix.Admin.Models
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100, ErrorMessage = "Role name must be between 3 and 100 characters", MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public List<int>? SelectedPermissionIds { get; set; }
    }

    public class EditRoleViewModel
    {
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100, ErrorMessage = "Role name must be between 3 and 100 characters", MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public List<int>? SelectedPermissionIds { get; set; }
    }
}
