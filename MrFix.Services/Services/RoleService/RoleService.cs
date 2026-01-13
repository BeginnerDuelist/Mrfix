namespace MrFix.Services.Services.RoleService;

using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Role;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.PermissionRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.Extensions.Logging;

public class RoleService(IRoleRepository roleRepository, IPermissionRepository permissionRepository, 
    IUnitOfWork unitOfWork, ILogger<RoleService> logger) : IRoleService
{
    private readonly IRoleRepository _roleRepository = roleRepository;
    private readonly IPermissionRepository _permissionRepository = permissionRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<RoleService> _logger = logger;

    public async Task<bool> UserHasRoleAsync(int userId, string roleName, CancellationToken cancellationToken = default)
    {
        return await _roleRepository.UserHasRoleAsync(userId, roleName, cancellationToken);
    }

    public async Task<List<Role>> GetUserRolesAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _roleRepository.GetUserRolesAsync(userId, cancellationToken);
    }

    public async Task<List<Role>> GetAllRolesAsync(CancellationToken cancellationToken = default)
    {
        return await _roleRepository.GetAllActiveAsync(cancellationToken);
    }

    public async Task AssignRoleAsync(int userId, string roleName, CancellationToken cancellationToken = default)
    {
        Role? role = await _roleRepository.GetByNameAsync(roleName, cancellationToken);
        if (role == null)
        {
            _logger.LogWarning("Attempted to assign non-existent role {RoleName} to user {UserId}", roleName, userId);
            return;
        }

        await _roleRepository.AddUserRoleAsync(userId, role.RoleId, cancellationToken);
        _logger.LogInformation("Assigned role {RoleName} to user {UserId}", roleName, userId);
    }

    public async Task RemoveRoleAsync(int userId, string roleName, CancellationToken cancellationToken = default)
    {
        Role? role = await _roleRepository.GetByNameAsync(roleName, cancellationToken);
        if (role == null)
        {
            _logger.LogWarning("Attempted to remove non-existent role {RoleName} from user {UserId}", roleName, userId);
            return;
        }

        await _roleRepository.RemoveUserRoleAsync(userId, role.RoleId, cancellationToken);
        _logger.LogInformation("Removed role {RoleName} from user {UserId}", roleName, userId);
    }

    public async Task<List<RoleWithPermissionsDto>> GetAllRolesWithPermissionsAsync(CancellationToken cancellationToken)
    {
        return await _roleRepository.GetAllRolesWithPermissionsAsync(cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateRoleStatusAsync(
        int roleId, bool isActive, int? currentUserId, CancellationToken cancellationToken)
    {
        Role? role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
        if (role == null)
        {
            return (false, new Dictionary<string, string> { { nameof(roleId), ErrorCodes.Role.RoleNotFound } });
        }

        role.IsActive = isActive;
        role.UpdatedBy = currentUserId;
        role.UpdatedAtUtc = DateTime.UtcNow;
        await _roleRepository.UpdateAsync(role, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    public async Task<(bool success, RoleWithPermissionsDto? data, Dictionary<string, string>? errors)> UpsertRoleAsync(
        int? roleId, UpsertRoleDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        Role? result = null;

        if (roleId == null)
        {
            result = await _createRoleAsync(dto, currentUserId, cancellationToken);
        }
        else
        {
            Role? role = await _roleRepository.GetByIdAsync(roleId.Value, cancellationToken);
            if (role == null)
            {
                return (false, null, new Dictionary<string, string> { { nameof(roleId), ErrorCodes.Role.RoleNotFound } });
            }

            result = await _updateRoleAsync(role, dto, currentUserId, cancellationToken);
        }

        if (result == null)
        {
            return (false, null, new Dictionary<string, string> { { nameof(result), ErrorCodes.Role.RoleNotFound } });
        }

        Role? roleWithPermissions = await _roleRepository.GetRoleWithPermissionsByIdAsync(result.RoleId, cancellationToken);
        
        if (roleWithPermissions == null)
        {
            return (false, null, new Dictionary<string, string> { { nameof(result.RoleId), ErrorCodes.Role.RoleNotFound } });
        }

        return (true, new RoleWithPermissionsDto(roleWithPermissions), null);
    }

    private async Task<Role> _createRoleAsync(UpsertRoleDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        Role newRole = new Role
        {
            Name = dto.Name,
            Description = dto.Description,
            IsActive = true,
            CreatedBy = currentUserId
        };

        await _roleRepository.AddAsync(newRole, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _updateRolePermissionsAsync(newRole.RoleId, dto.PermissionIds, cancellationToken);

        return newRole;
    }

    private async Task<Role> _updateRoleAsync(Role role, UpsertRoleDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        role.Name = dto.Name;
        role.Description = dto.Description;
        role.UpdatedBy = currentUserId;
        role.UpdatedAtUtc = DateTime.UtcNow;

        await _roleRepository.UpdateAsync(role, cancellationToken);

        await _updateRolePermissionsAsync(role.RoleId, dto.PermissionIds, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return role;
    }

    private async Task _updateRolePermissionsAsync(int roleId, List<int> permissionIds, CancellationToken cancellationToken)
    {
        List<RolePermission> existing = await _permissionRepository.GetAllRolePermissionsAsync(roleId, cancellationToken);
        if (existing.Any())
        {
            _permissionRepository.RemoveRolePermissions(existing);
        }

        if (permissionIds.Any())
        {
            List<RolePermission> newPermissions = permissionIds.Select(permissionId => new RolePermission
            {
                RoleId = roleId,
                PermissionId = permissionId
            }).ToList();

            await _permissionRepository.AddRolePermissionsAsync(newPermissions, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> DeleteRoleAsync(
        int roleId, CancellationToken cancellationToken)
    {
        bool deleted = await _roleRepository.DeleteAsync(roleId, cancellationToken);
        if (!deleted)
        {
            return (false, new Dictionary<string, string> { { nameof(roleId), ErrorCodes.Role.RoleNotFound } });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return (true, null);
    }
}








