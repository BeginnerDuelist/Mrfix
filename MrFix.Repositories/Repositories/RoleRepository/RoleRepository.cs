namespace MrFix.Repositories_.Repositories.RoleRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Models.Dto.Role;
using MrFix.Shared.Models.Tables;

public class RoleRepository(ApplicationDbContext dbContext) : IRoleRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Role?> GetByIdAsync(int roleId, CancellationToken cancellationToken)
    {
        return await _dbContext.Roles
            .FirstOrDefaultAsync(r => r.RoleId == roleId, cancellationToken);
    }

    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _dbContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
    }

    public async Task<List<Role>> GetAllActiveAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Roles
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.RoleId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RoleWithPermissionsDto>> GetAllRolesWithPermissionsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Roles
            .AsNoTracking()
            .Select(RoleWithPermissionsDto.Projection)
            .ToListAsync(cancellationToken);
    }

    public async Task<Role?> GetRoleWithPermissionsByIdAsync(int roleId, CancellationToken cancellationToken)
    {
        return await _dbContext.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .Include(r => r.CreatedByUser)
            .Include(r => r.UpdatedByUser)
            .FirstOrDefaultAsync(r => r.RoleId == roleId, cancellationToken);
    }

    public async Task<List<Role>> GetUserRolesAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr => ucr.UserId == userId)
            .Include(ucr => ucr.Role)
            .Select(ucr => ucr.Role)
            .Where(r => r.IsActive)
            .Distinct()
            .OrderBy(r => r.RoleId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> UserHasRoleAsync(int userId, string roleName, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr => ucr.UserId == userId)
            .AnyAsync(ucr => ucr.Role.Name == roleName && ucr.Role.IsActive, cancellationToken);
    }

    public async Task<bool> UserHasAnyRoleAsync(int userId, IEnumerable<string> roleNames, CancellationToken cancellationToken)
    {
        return await _dbContext.UserCompanyRoles
            .AsNoTracking()
            .Where(ucr => ucr.UserId == userId)
            .AnyAsync(ucr => roleNames.Contains(ucr.Role.Name) && ucr.Role.IsActive, cancellationToken);
    }

    public async Task AddUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken)
    {
        await _addUserCompanyRoleAsync(userId, roleId, null, cancellationToken);
    }

    private async Task _addUserCompanyRoleAsync(int userId, int roleId, int? companyId, CancellationToken cancellationToken)
    {
        bool alreadyHasRole = await _dbContext.UserCompanyRoles
            .AnyAsync(ucr => ucr.UserId == userId && ucr.RoleId == roleId && ucr.CompanyId == companyId, cancellationToken);

        if (!alreadyHasRole)
        {
            await _dbContext.UserCompanyRoles.AddAsync(new UserCompanyRole
            {
                UserId = userId,
                RoleId = roleId,
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow
            }, cancellationToken);
        }
    }

    public async Task RemoveUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken)
    {
        List<UserCompanyRole> userCompanyRoles = await _dbContext.UserCompanyRoles
            .Where(ucr => ucr.UserId == userId && ucr.RoleId == roleId)
            .ToListAsync(cancellationToken);

        if (userCompanyRoles.Any())
        {
            _dbContext.UserCompanyRoles.RemoveRange(userCompanyRoles);
        }
    }

    public async Task RemoveAllUserRolesAsync(int userId, CancellationToken cancellationToken)
    {
        List<UserCompanyRole> userCompanyRoles = await _dbContext.UserCompanyRoles
            .Where(ucr => ucr.UserId == userId)
            .ToListAsync(cancellationToken);

        if (userCompanyRoles.Any())
        {
            _dbContext.UserCompanyRoles.RemoveRange(userCompanyRoles);
        }
    }

    public async Task UpdateAsync(Role role, CancellationToken cancellationToken)
    {
        _dbContext.Roles.Update(role);
        await Task.CompletedTask;
    }

    public async Task<Role> AddAsync(Role role, CancellationToken cancellationToken)
    {
        await _dbContext.Roles.AddAsync(role, cancellationToken);
        return role;
    }

    public async Task<bool> DeleteAsync(int roleId, CancellationToken cancellationToken)
    {
        Role? role = await GetByIdAsync(roleId, cancellationToken);
        if (role == null)
        {
            return false;
        }
        _dbContext.Roles.Remove(role);
        return true;
    }
}
