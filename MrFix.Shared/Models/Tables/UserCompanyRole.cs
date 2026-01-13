namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Tables.Base;

public class UserCompanyRole : BaseTable
{
    public int UserCompanyRoleId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? CompanyId { get; set; } // Null for global roles
    public Company? Company { get; set; }

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
