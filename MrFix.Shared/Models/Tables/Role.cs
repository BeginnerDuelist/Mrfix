namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Tables.Base;

public class Role : BaseTable
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<UserCompanyRole> UserCompanyRoles { get; set; } = new List<UserCompanyRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    // Seed data
    public static Role[] SeedData()
    {
        return new[]
        {
            new Role
            {
                RoleId = 1,
                Name = "Guest",
                Description = "Unauthenticated visitor with view-only access",
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Role
            {
                RoleId = 2,
                Name = "User",
                Description = "Registered client who can request quotes and leave reviews",
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Role
            {
                RoleId = 3,
                Name = "Professional",
                Description = "Individual professional with verified profile",
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Role
            {
                RoleId = 4,
                Name = "Company",
                Description = "Company account with team management capabilities",
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Role
            {
                RoleId = 5,
                Name = "Manager",
                Description = "Moderator who verifies documents and reviews",
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Role
            {
                RoleId = 6,
                Name = "Admin",
                Description = "Full system administrator access",
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };
    }
}
