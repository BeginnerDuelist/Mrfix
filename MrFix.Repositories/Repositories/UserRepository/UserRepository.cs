namespace MrFix.Repositories_.Repositories.UserRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Permission;
using MrFix.Shared.Models.Dto.User;
using MrFix.Shared.Models.Tables;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    #region User Basic Operations

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.UserId == userId, cancellationToken);
    }

    public async Task<List<UserListDto>> GetAllUsersWithRolesAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .OrderBy(u => u.CreatedAtUtc)
            .Select(UserListDto.Projection)
            .ToListAsync(cancellationToken);
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
        return user;
    }

    public async Task<User> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _dbContext.Users.Update(user);
        return user;
    }

    public async Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken)
    {
        User? user = await GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return false;
        }
        _dbContext.Users.Remove(user);
        return true;
    }

    #endregion

    #region User Avatar Operations

    public async Task<string?> GetAvatarReferenceAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(user => user.UserId == userId)
            .Select(user => user.AvatarStorageReference)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateAvatarAsync(int userId, string? avatarStorageReference, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Users
            .Where(user => user.UserId == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.AvatarStorageReference, avatarStorageReference)
                .SetProperty(u => u.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAvatarAsync(int userId, CancellationToken cancellationToken)
    {
        return await UpdateAvatarAsync(userId, null, cancellationToken);
    }

    #endregion

    #region User Profile Operations

    public async Task<GetUserProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken)
    {
        GetUserProfileDto user = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.UserId == userId)
            .Select(u => new GetUserProfileDto(u))
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return null;
        }

        bool hasProfessionalProfile = await _dbContext.ProfessionalProfiles
            .AnyAsync(p => p.UserId == userId, cancellationToken);

        int? professionalId = hasProfessionalProfile
            ? await _dbContext.ProfessionalProfiles
                .Where(p => p.UserId == userId)
                .Select(p => (int?)p.ProfessionalProfileId)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        user.HasProfessionalProfile = hasProfessionalProfile;
        user.ProfessionalProfileId = professionalId;

        return user;
    }

    public async Task<bool> UpdateProfileAsync(int userId, string fullName, string? phoneNumber, Language preferredLanguage, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Users
            .Where(user => user.UserId == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.FullName, fullName)
                .SetProperty(u => u.PhoneNumber, phoneNumber)
                .SetProperty(u => u.PreferredLanguage, preferredLanguage)
                .SetProperty(u => u.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> UpdateEmailAsync(int userId, string email, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Users
            .Where(user => user.UserId == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.Email, email)
                .SetProperty(u => u.EmailVerified, false)
                .SetProperty(u => u.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> UpdatePasswordAsync(int userId, string passwordHash, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Users
            .Where(user => user.UserId == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.PasswordHash, passwordHash)
                .SetProperty(u => u.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    #endregion

    #region User Company Roles

    public async Task<List<UserCompanyRole>> GetUserCompanyRolesAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr => ucr.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<UserCompanyRole>> GetUserCompanyRolesWithDetailsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr => ucr.UserId == userId)
            .Include(ucr => ucr.Role)
            .Include(ucr => ucr.Company)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserCompanyRole?> GetUserCompanyRoleByIdAsync(int userCompanyRoleId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Include(ucr => ucr.Role)
            .Include(ucr => ucr.Company)
            .FirstOrDefaultAsync(ucr => ucr.UserCompanyRoleId == userCompanyRoleId, cancellationToken);
    }

    public async Task AddUserCompanyRoleAsync(UserCompanyRole userCompanyRole, CancellationToken cancellationToken)
    {
        await _dbContext.UserCompanyRoles.AddAsync(userCompanyRole, cancellationToken);
    }

    public void RemoveUserCompanyRole(UserCompanyRole userCompanyRole)
    {
        _dbContext.UserCompanyRoles.Remove(userCompanyRole);
    }

    #endregion

    #region User Permission Restrictions

    public async Task<List<UserPermissionRestriction>> GetUserRestrictionsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserPermissionRestrictions
            .AsNoTracking()
            .Where(upr => upr.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<UserPermissionRestrictionDto>> GetUserRestrictionsWithDetailsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserPermissionRestrictions
           .AsNoTracking()
           .Where(upr => upr.UserId == userId)
           .Select(upr => new UserPermissionRestrictionDto(upr))
           .OrderByDescending(upr => upr.CreatedAtUtc)
           .ToListAsync(cancellationToken);
    }

    public async Task<UserPermissionRestriction?> GetUserRestrictionAsync(
        int userId,
        int permissionId,
        int? companyId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.UserPermissionRestrictions
            .FirstOrDefaultAsync(upr =>
                upr.UserId == userId &&
                upr.PermissionId == permissionId &&
                (upr.CompanyId == companyId || upr.CompanyId == null && companyId == null),
                cancellationToken);
    }

    public async Task<bool> IsPermissionRestrictedAsync(
        int userId,
        string permissionCode,
        int? companyId,
        CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;

        return await _dbContext.UserPermissionRestrictions
            .AsNoTracking()
            .Where(upr =>
                upr.UserId == userId &&
                upr.Permission.Code == permissionCode &&
                (companyId == null || upr.CompanyId == null || upr.CompanyId == companyId) &&
                (upr.ExpiresAtUtc == null || upr.ExpiresAtUtc > now))
            .AnyAsync(cancellationToken);
    }

    public async Task AddRestrictionAsync(UserPermissionRestriction restriction, CancellationToken cancellationToken)
    {
        await _dbContext.UserPermissionRestrictions.AddAsync(restriction, cancellationToken);
    }

    public async Task UpdateRestrictionAsync(UserPermissionRestriction restriction, CancellationToken cancellationToken)
    {
        _dbContext.UserPermissionRestrictions.Update(restriction);
    }

    public void RemoveRestriction(UserPermissionRestriction restriction)
    {
        _dbContext.UserPermissionRestrictions.Remove(restriction);
    }

    public async Task<List<UserPermissionRestriction>> GetExpiredRestrictionsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.UserPermissionRestrictions
            .Where(upr => upr.ExpiresAtUtc != null && upr.ExpiresAtUtc <= DateTime.UtcNow)
            .ToListAsync(cancellationToken);
    }

    public void RemoveRestrictions(List<UserPermissionRestriction> restrictions)
    {
        _dbContext.UserPermissionRestrictions.RemoveRange(restrictions);
    }

    #endregion

    #region User Permissions

    public async Task<bool> UserHasPermissionAsync(
        int userId,
        string permissionCode,
        int? companyId,
        bool strict,
        CancellationToken cancellationToken)
    {
        bool isRestricted = await IsPermissionRestrictedAsync(userId, permissionCode, companyId, cancellationToken);

        if (isRestricted)
        {
            return false;
        }

        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr =>
                ucr.UserId == userId &&
                (companyId == null 
                    ? ucr.CompanyId == null
                    : ucr.CompanyId == companyId || ucr.CompanyId == null))
            .SelectMany(ucr => ucr.Role.RolePermissions
                .Where(rp => rp.Permission.Code == permissionCode))
            .AnyAsync(cancellationToken);
    }

    public async Task<List<string>> GetUserPermissionCodesAsync(int userId, int? companyId, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;

        List<string> grantedPermissions = await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr =>
                ucr.UserId == userId &&
                (companyId == null || ucr.CompanyId == companyId || ucr.CompanyId == null))
            .SelectMany(ucr => ucr.Role.RolePermissions
                .Select(rp => rp.Permission.Code))
            .Distinct()
            .ToListAsync(cancellationToken);

        HashSet<string> restrictedPermissions = await _dbContext.UserPermissionRestrictions
            .AsNoTracking()
            .Where(upr =>
                upr.UserId == userId &&
                (companyId == null || upr.CompanyId == null || upr.CompanyId == companyId) &&
                (upr.ExpiresAtUtc == null || upr.ExpiresAtUtc > now))
            .Select(upr => upr.Permission.Code)
            .ToHashSetAsync(cancellationToken);

        return grantedPermissions.Except(restrictedPermissions).ToList();
    }

    #endregion
}


