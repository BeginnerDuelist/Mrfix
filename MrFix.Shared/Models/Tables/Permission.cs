namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Tables.Base;

public class Permission : BaseTable
{
    public int PermissionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<UserPermissionRestriction> UserPermissionRestrictions { get; set; } = new List<UserPermissionRestriction>();

    // Seed data
    public static Permission[] SeedData()
    {
        return new[]
        {
            new Permission
            {
                PermissionId = 1,
                Code = "ManageReviews",
                Name = "Manage Reviews",
                Description = "Create, edit, and delete reviews",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 2,
                Code = "ManageJobRequests",
                Name = "Manage Job Requests",
                Description = "Create and manage job requests",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 3,
                Code = "ManageQuotes",
                Name = "Manage Quotes",
                Description = "Create and manage quotes",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 4,
                Code = "ManageUsers",
                Name = "Manage Users",
                Description = "Create, edit, and manage users",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 5,
                Code = "ManageRoles",
                Name = "Manage Roles",
                Description = "View and manage roles and permissions",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 7,
                Code = "ManageSystemSettings",
                Name = "Manage System Settings",
                Description = "Configure system settings",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 8,
                Code = "ViewLogs",
                Name = "View Logs",
                Description = "View system logs",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 9,
                Code = "ManageLogs",
                Name = "Manage Logs",
                Description = "Manage and delete system logs",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 10,
                Code = "ManageCategories",
                Name = "Manage Categories",
                Description = "Create, edit, and delete categories",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 11,
                Code = "ManageCompanies",
                Name = "Manage Companies",
                Description = "Create, edit, and manage companies",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 12,
                Code = "ManageFAQs",
                Name = "Manage FAQs",
                Description = "Create, edit, and delete FAQs",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 13,
                Code = "ManageLocations",
                Name = "Manage Locations",
                Description = "Manage districts and localities",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Permission
            {
                PermissionId = 14,
                Code = "ManageProfessionals",
                Name = "Manage Professionals",
                Description = "Manage professional profiles and verifications",
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };
    }
}
