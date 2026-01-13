namespace MrFix.Shared.Models.Tables;

public class RolePermission
{
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public int PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;

    // Seed data - Assign permissions to roles
    public static RolePermission[] SeedData()
    {
        return new[]
        {
            // Admin (RoleId: 6) - Has ALL permissions
            new RolePermission { RoleId = 6, PermissionId = 1 },  // ManageReviews
            new RolePermission { RoleId = 6, PermissionId = 2 },  // ManageJobRequests
            new RolePermission { RoleId = 6, PermissionId = 3 },  // ManageQuotes
            new RolePermission { RoleId = 6, PermissionId = 4 },  // ManageUsers
            new RolePermission { RoleId = 6, PermissionId = 5 },  // ManageRoles
            new RolePermission { RoleId = 6, PermissionId = 7 },  // ManageSystemSettings
            new RolePermission { RoleId = 6, PermissionId = 8 },  // ViewLogs
            new RolePermission { RoleId = 6, PermissionId = 9 },  // ManageLogs
            new RolePermission { RoleId = 6, PermissionId = 10 }, // ManageCategories
            new RolePermission { RoleId = 6, PermissionId = 11 }, // ManageCompanies
            new RolePermission { RoleId = 6, PermissionId = 12 }, // ManageFAQs
            new RolePermission { RoleId = 6, PermissionId = 13 }, // ManageLocations
            new RolePermission { RoleId = 6, PermissionId = 14 }, // ManageProfessionals

            // Manager (RoleId: 5) - Limited admin permissions
            new RolePermission { RoleId = 5, PermissionId = 1 },  // ManageReviews
            new RolePermission { RoleId = 5, PermissionId = 8 },  // ViewLogs
            new RolePermission { RoleId = 5, PermissionId = 10 }, // ManageCategories
            new RolePermission { RoleId = 5, PermissionId = 12 }, // ManageFAQs
            new RolePermission { RoleId = 5, PermissionId = 14 }, // ManageProfessionals

            // User (RoleId: 2) - Can write reviews and request jobs
            new RolePermission { RoleId = 2, PermissionId = 1 },  // ManageReviews
            new RolePermission { RoleId = 2, PermissionId = 2 },  // ManageJobRequests

            // Professional (RoleId: 3) - Can respond to job requests with quotes
            new RolePermission { RoleId = 3, PermissionId = 3 },  // ManageQuotes

            // Company (RoleId: 4) - Similar to Professional
            new RolePermission { RoleId = 4, PermissionId = 3 },  // ManageQuotes
        };
    }
}
