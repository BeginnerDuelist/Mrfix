namespace MrFix.Repositories_.Repositories.RoleRepository;

using MrFix.Shared.Models.Dto.Role;
using MrFix.Shared.Models.Tables;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int roleId, CancellationToken cancellationToken);
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<List<Role>> GetAllActiveAsync(CancellationToken cancellationToken);
    Task<List<RoleWithPermissionsDto>> GetAllRolesWithPermissionsAsync(CancellationToken cancellationToken);
    Task<Role?> GetRoleWithPermissionsByIdAsync(int roleId, CancellationToken cancellationToken);
    Task<List<Role>> GetUserRolesAsync(int userId, CancellationToken cancellationToken);
    Task<bool> UserHasRoleAsync(int userId, string roleName, CancellationToken cancellationToken);
    Task<bool> UserHasAnyRoleAsync(int userId, IEnumerable<string> roleNames, CancellationToken cancellationToken);
    Task AddUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken);
    Task RemoveUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken);
    Task RemoveAllUserRolesAsync(int userId, CancellationToken cancellationToken);
    Task UpdateAsync(Role role, CancellationToken cancellationToken);
    Task<Role> AddAsync(Role role, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int roleId, CancellationToken cancellationToken);
}
