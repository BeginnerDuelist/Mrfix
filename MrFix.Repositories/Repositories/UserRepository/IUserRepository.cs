namespace MrFix.Repositories_.Repositories.UserRepository;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Permission;
using MrFix.Shared.Models.Dto.User;
using MrFix.Shared.Models.Tables;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken);

    Task<List<UserListDto>> GetAllUsersWithRolesAsync(CancellationToken cancellationToken);

    Task<User> AddAsync(User user, CancellationToken cancellationToken);

    Task<User> UpdateAsync(User user, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken);

    Task<string?> GetAvatarReferenceAsync(int userId, CancellationToken cancellationToken);

    Task<bool> UpdateAvatarAsync(int userId, string? avatarStorageReference, CancellationToken cancellationToken);

    Task<bool> DeleteAvatarAsync(int userId, CancellationToken cancellationToken);

    Task<GetUserProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken);

    Task<bool> UpdateProfileAsync(int userId, string fullName, string? phoneNumber, Language preferredLanguage, CancellationToken cancellationToken);

    Task<bool> UpdateEmailAsync(int userId, string email, CancellationToken cancellationToken);

    Task<bool> UpdatePasswordAsync(int userId, string passwordHash, CancellationToken cancellationToken);

    // User company roles
    Task<List<UserCompanyRole>> GetUserCompanyRolesAsync(int userId, CancellationToken cancellationToken);
    Task<List<UserCompanyRole>> GetUserCompanyRolesWithDetailsAsync(int userId, CancellationToken cancellationToken);
    Task<UserCompanyRole?> GetUserCompanyRoleByIdAsync(int userCompanyRoleId, CancellationToken cancellationToken);
    Task AddUserCompanyRoleAsync(UserCompanyRole userCompanyRole, CancellationToken cancellationToken);
    void RemoveUserCompanyRole(UserCompanyRole userCompanyRole);

    // User permission restrictions
    Task<List<UserPermissionRestriction>> GetUserRestrictionsAsync(int userId, CancellationToken cancellationToken);
    Task<List<UserPermissionRestrictionDto>> GetUserRestrictionsWithDetailsAsync(int userId, CancellationToken cancellationToken);
    Task<UserPermissionRestriction?> GetUserRestrictionAsync(int userId, int permissionId, int? companyId, CancellationToken cancellationToken);
    Task<bool> IsPermissionRestrictedAsync(int userId, string permissionCode, int? companyId, CancellationToken cancellationToken);
    Task AddRestrictionAsync(UserPermissionRestriction restriction, CancellationToken cancellationToken);
    Task UpdateRestrictionAsync(UserPermissionRestriction restriction, CancellationToken cancellationToken);
    void RemoveRestriction(UserPermissionRestriction restriction);
    Task<List<UserPermissionRestriction>> GetExpiredRestrictionsAsync(CancellationToken cancellationToken);
    void RemoveRestrictions(List<UserPermissionRestriction> restrictions);

    // User permissions
    Task<bool> UserHasPermissionAsync(int userId, string permissionCode, int? companyId, bool strict, CancellationToken cancellationToken);
    Task<List<string>> GetUserPermissionCodesAsync(int userId, int? companyId, CancellationToken cancellationToken);
}


