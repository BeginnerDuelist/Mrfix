namespace MrFix.Services.Services.PermissionService;

using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Permission;
using Permission = MrFix.Shared.Models.Tables.Permission;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.PermissionRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UserRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.Extensions.Logging;

public class PermissionService(
    IPermissionRepository permissionRepository,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork,
    ILogger<PermissionService> logger) : IPermissionService
{
    private readonly IPermissionRepository _permissionRepository = permissionRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IRoleRepository _roleRepository = roleRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<PermissionService> _logger = logger;

    public async Task<List<PermissionDto>> GetAllPermissionsAsync(CancellationToken cancellationToken)
    {
        List<Permission> permissions = await _permissionRepository.GetAllAsync(cancellationToken);
        return permissions.Select(p => new PermissionDto(p)).ToList();
    }

    public async Task<List<RolePermissionDto>> GetRolePermissionsAsync(int roleId, CancellationToken cancellationToken)
    {
        List<RolePermission> rolePermissions = await _permissionRepository
            .GetRolePermissionEntitiesAsync(roleId, cancellationToken);
        return rolePermissions.Select(rp => new RolePermissionDto(rp)).ToList();
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateRolePermissionsAsync(int roleId, List<int> permissionIds, int? currentUserId, CancellationToken cancellationToken)
    {
        Role? role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
        if (role == null)
        {
            return (false, new Dictionary<string, string> { { nameof(roleId), ErrorCodes.Role.RoleNotFound } });
        }

        List<RolePermission> existing = await _permissionRepository.GetAllRolePermissionsAsync(roleId, cancellationToken);
        
        if (existing.Any())
        {
            _permissionRepository.RemoveRolePermissions(existing);
        }

        List<RolePermission> newPermissions = permissionIds
            .Select(permissionId => new RolePermission
            {
                RoleId = roleId,
                PermissionId = permissionId
            })
            .ToList();

        role.UpdatedBy = currentUserId;
        role.UpdatedAtUtc = DateTime.UtcNow;

        await _permissionRepository.AddRolePermissionsAsync(newPermissions, cancellationToken);
        await _roleRepository.UpdateAsync(role, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation($"Updated role {roleId} permissions: {permissionIds.Count} permissions assigned.");

        return (true, null);
    }

    public async Task<bool> HasPermissionAsync(int userId, string permissionCode, int? companyId, CancellationToken cancellationToken)
    {
        bool hasPermission = await _userRepository
            .UserHasPermissionAsync(userId, permissionCode, companyId, strict: false, cancellationToken);

        return hasPermission;
    }

    public async Task<List<string>> GetUserPermissionCodesAsync(int userId, int? companyId, CancellationToken cancellationToken)
    {
        return await _userRepository.GetUserPermissionCodesAsync(userId, companyId, cancellationToken);
    }

    public async Task<List<UserPermissionRestrictionDto>> GetUserRestrictionsAsync(int userId, CancellationToken cancellationToken)
    {
        return await _userRepository
            .GetUserRestrictionsWithDetailsAsync(userId, cancellationToken);
    }

    //TODO
    public async Task<bool> AddRestrictionAsync(
        int userId,
        int permissionId,
        int? companyId,
        string reason,
        DateTime? expiresAtUtc,
        int createdByUserId,
        CancellationToken cancellationToken)
    {
        UserPermissionRestriction? existing = await _userRepository
            .GetUserRestrictionAsync(userId, permissionId, companyId, cancellationToken);

        if (existing != null)
        {
            existing.Reason = reason;
            existing.ExpiresAtUtc = expiresAtUtc;
            existing.CreatedAtUtc = DateTime.UtcNow;
            existing.CreatedBy = createdByUserId;

            await _userRepository.UpdateRestrictionAsync(existing, cancellationToken);

            _logger.LogInformation($"Updated permission restriction for user {userId}, permission {permissionId}, company {companyId}");
        }
        else
        {
            UserPermissionRestriction newRestriction = new UserPermissionRestriction
            {
                UserId = userId,
                PermissionId = permissionId,
                CompanyId = companyId,
                Reason = reason,
                ExpiresAtUtc = expiresAtUtc,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdByUserId
            };

            await _userRepository.AddRestrictionAsync(newRestriction, cancellationToken);

            _logger.LogInformation($"Added permission restriction for user {userId}, permission {permissionId}, company {companyId}");
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RemoveRestrictionAsync(int userId, int permissionId, int? companyId, CancellationToken cancellationToken)
    {
        UserPermissionRestriction? restriction = await _userRepository
            .GetUserRestrictionAsync(userId, permissionId, companyId, cancellationToken);

        if (restriction == null)
        {
            return false;
        }

        _userRepository.RemoveRestriction(restriction);

        int affected = await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (affected > 0)
        {
            _logger.LogInformation($"Removed permission restriction for user {userId}, permission {permissionId}, company {companyId}");
            return true;
        }

        return false;
    }

    public async Task CleanupExpiredRestrictionsAsync(CancellationToken cancellationToken)
    {
        List<UserPermissionRestriction> expired = await _userRepository
            .GetExpiredRestrictionsAsync(cancellationToken);

        if (expired.Any())
        {
            _userRepository.RemoveRestrictions(expired);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"Cleaned up {expired.Count} expired permission restrictions");
        }
    }
}
