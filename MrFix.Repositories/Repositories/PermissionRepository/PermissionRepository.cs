namespace MrFix.Repositories_.Repositories.PermissionRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Models.Tables;

public class PermissionRepository(ApplicationDbContext dbContext) : IPermissionRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    #region Permission Queries

    public async Task<Permission?> GetByIdAsync(int permissionId, CancellationToken cancellationToken)
    {
        return await _dbContext.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PermissionId == permissionId, cancellationToken);
    }

    public async Task<Permission?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return await _dbContext.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Code == code, cancellationToken);
    }

    public async Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Permission>> GetByIdsAsync(List<int> permissionIds, CancellationToken cancellationToken)
    {
        return await _dbContext.Permissions
            .AsNoTracking()
            .Where(p => permissionIds.Contains(p.PermissionId))
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region Role Permissions

    public async Task<List<Permission>> GetRolePermissionsAsync(int roleId, CancellationToken cancellationToken)
    {
        return await _dbContext.RolePermissions
            .AsNoTracking()
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.Permission)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RolePermission>> GetRolePermissionEntitiesAsync(int roleId, CancellationToken cancellationToken)
    {
        return await _dbContext.RolePermissions
            .AsNoTracking()
            .Where(rp => rp.RoleId == roleId)
            .Include(rp => rp.Permission)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> RolePermissionExistsAsync(int roleId, int permissionId, CancellationToken cancellationToken)
    {
        return await _dbContext.RolePermissions
            .AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId, cancellationToken);
    }

    public async Task AddRolePermissionAsync(int roleId, int permissionId, CancellationToken cancellationToken)
    {
        await _dbContext.RolePermissions.AddAsync(new RolePermission
        {
            RoleId = roleId,
            PermissionId = permissionId
        }, cancellationToken);
    }

    public async Task<RolePermission?> GetRolePermissionAsync(int roleId, int permissionId, CancellationToken cancellationToken)
    {
        return await _dbContext.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId, cancellationToken);
    }

    public void RemoveRolePermission(RolePermission rolePermission)
    {
        _dbContext.RolePermissions.Remove(rolePermission);
    }

    public async Task<List<RolePermission>> GetAllRolePermissionsAsync(int roleId, CancellationToken cancellationToken)
    {
        return await _dbContext.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync(cancellationToken);
    }

    public void RemoveRolePermissions(List<RolePermission> rolePermissions)
    {
        _dbContext.RolePermissions.RemoveRange(rolePermissions);
    }

    public async Task AddRolePermissionsAsync(List<RolePermission> rolePermissions, CancellationToken cancellationToken)
    {
        await _dbContext.RolePermissions.AddRangeAsync(rolePermissions, cancellationToken);
    }

    #endregion
}
