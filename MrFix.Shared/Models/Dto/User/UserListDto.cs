namespace MrFix.Shared.Models.Dto.User;

using MrFix.Shared.Models.Tables;
using System.Linq.Expressions;

public class UserListDto
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool EmailVerified { get; set; }
    public bool PhoneVerified { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Role { get; set; }

    public static Expression<Func<User, UserListDto>> Projection => u => new UserListDto
    {
        UserId = u.UserId,
        Email = u.Email,
        FullName = u.FullName,
        PhoneNumber = u.PhoneNumber,
        EmailVerified = u.EmailVerified,
        PhoneVerified = u.PhoneVerified,
        IsActive = u.IsActive,
        CreatedAtUtc = u.CreatedAtUtc,
        Role = u.UserCompanyRoles
             .Select(ucr => ucr.Role.Name)
             .FirstOrDefault()
    };

    public UserListDto()
    {
    }
}
