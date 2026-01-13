namespace MrFix.Services.Services.UserService;

using Microsoft.AspNetCore.Http;
using MrFix.Shared.Models.Dto.Avatar;
using MrFix.Shared.Models.Dto.User;

public interface IUserService
{
    Task<AvatarDto> GetAvatarAsync(int userId, CancellationToken cancellationToken);
    
    Task<(bool success, AvatarDto data, Dictionary<string, string> errors)> UpdateAvatarAsync(
        int userId, IFormFile file, CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> DeleteAvatarAsync(
        int userId, CancellationToken cancellationToken);
    
    Task<Stream?> GetAvatarStreamAsync(string storageReference);
    
    Task<GetUserProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> UpdateProfileAsync(
        int userId, UpdateUserProfileDto dto, CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> ChangeEmailAsync(
        int userId, ChangeEmailDto dto, CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> ChangePasswordAsync(
        int userId, ChangePasswordDto dto, CancellationToken cancellationToken);
    
    Task<List<UserListDto>> GetAllUsersAsync(CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> UpdateUserStatusAsync(
        int userId, bool isActive, CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> DeleteUserAsync(
        int userId, CancellationToken cancellationToken);
}

