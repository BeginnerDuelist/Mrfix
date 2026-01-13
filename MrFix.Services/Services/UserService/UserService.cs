namespace MrFix.Services.Services.UserService;

using System;
using System.Collections.Generic;
using System.Security.Claims;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Avatar;
using MrFix.Shared.Models.Dto.User;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.UserRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.AspNetCore.Http;
using MrFix.Services.Services.FileStorageService;
using Microsoft.Extensions.Logging;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IFileStorageService fileStorageService,
        IHttpContextAccessor httpContextAccessor,
        IUnitOfWork unitOfWork,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _fileStorageService = fileStorageService;
        _httpContextAccessor = httpContextAccessor;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<AvatarDto> GetAvatarAsync(int userId, CancellationToken cancellationToken)
    {
        string? avatarReference = await _userRepository.GetAvatarReferenceAsync(userId, cancellationToken);
        return new AvatarDto(avatarReference);
    }

    public async Task<(bool success, AvatarDto data, Dictionary<string, string> errors)> UpdateAvatarAsync(
        int userId, IFormFile file, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            string? oldAvatarReference = await _userRepository.GetAvatarReferenceAsync(userId, cancellationToken);

            await using MemoryStream ms = new MemoryStream();
            await file.CopyToAsync(ms, cancellationToken);
            byte[] fileContents = ms.ToArray();

            string? newAvatarReference = await _fileStorageService.SaveAvatarAsync(file.FileName, fileContents);
            if (string.IsNullOrEmpty(newAvatarReference))
            {
                errors.Add(nameof(file), ErrorCodes.Avatar.UploadFailed);
                return (false, null, errors);
            }

            bool result = await _userRepository.UpdateAvatarAsync(userId, newAvatarReference, cancellationToken);
            if (!result)
            {
                await _fileStorageService.DeleteAvatarAsync(newAvatarReference);
                errors.Add(nameof(file), ErrorCodes.Avatar.UpdateFailed);
                return (false, null, errors);
            }

            if (!string.IsNullOrEmpty(oldAvatarReference))
            {
                await _fileStorageService.DeleteAvatarAsync(oldAvatarReference);
            }

            return (true, new AvatarDto(newAvatarReference), null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating avatar for user {UserId}", userId);
            errors.Add(nameof(file), ErrorCodes.Avatar.UpdateFailed);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> DeleteAvatarAsync(
        int userId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            string? oldAvatarReference = await _userRepository.GetAvatarReferenceAsync(userId, cancellationToken);

            if (!string.IsNullOrEmpty(oldAvatarReference))
            {
                bool dbResult = await _userRepository.DeleteAvatarAsync(userId, cancellationToken);
                if (dbResult)
                {
                    await _fileStorageService.DeleteAvatarAsync(oldAvatarReference);
                }
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting avatar for user {UserId}", userId);
            errors.Add("avatar", ErrorCodes.Avatar.DeleteFailed);
            return (false, errors);
        }
    }

    public Task<Stream?> GetAvatarStreamAsync(string storageReference)
    {
        if (string.IsNullOrEmpty(storageReference))
        {
            return null;
        }

        return _fileStorageService.GetAvatarAsync(storageReference);
    }

    public Task<GetUserProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken)
    {
        return _userRepository.GetProfileAsync(userId, cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateProfileAsync(
        int userId, UpdateUserProfileDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            bool result = await _userRepository.UpdateProfileAsync(
                userId, 
                dto.FullName.Trim(), 
                string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim(),
                dto.PreferredLanguage,
                cancellationToken);

            if (!result)
            {
                errors.Add(nameof(dto.FullName), ErrorCodes.User.UpdateProfileFailed);
                return (false, errors);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating profile for user {UserId}", userId);
            errors.Add(nameof(dto.FullName), ErrorCodes.User.UpdateProfileFailed);
            return (false, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> ChangeEmailAsync(
        int userId, ChangeEmailDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Verify current password
            User? user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                errors.Add(nameof(userId), ErrorCodes.User.UserNotFound);
                return (false, errors);
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                errors.Add(nameof(dto.Password), ErrorCodes.User.PasswordIncorrect);
                return (false, errors);
            }

            // Check if email is already taken
            string normalizedEmail = dto.NewEmail.Trim();
            User? existingUser = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
            if (existingUser != null && existingUser.UserId != userId)
            {
                errors.Add(nameof(dto.NewEmail), ErrorCodes.User.EmailAlreadyExists);
                return (false, errors);
            }

            bool result = await _userRepository.UpdateEmailAsync(userId, normalizedEmail, cancellationToken);
            if (!result)
            {
                errors.Add(nameof(dto.NewEmail), ErrorCodes.User.ChangeEmailFailed);
                return (false, errors);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing email for user {UserId}", userId);
            errors.Add(nameof(dto.NewEmail), ErrorCodes.User.ChangeEmailFailed);
            return (false, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> ChangePasswordAsync(
        int userId, ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Verify current password
            User? user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                errors.Add(nameof(userId), ErrorCodes.User.UserNotFound);
                return (false, errors);
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            {
                errors.Add(nameof(dto.CurrentPassword), ErrorCodes.User.PasswordIncorrect);
                return (false, errors);
            }

            // Hash new password
            string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            bool result = await _userRepository.UpdatePasswordAsync(userId, newPasswordHash, cancellationToken);
            if (!result)
            {
                errors.Add(nameof(dto.NewPassword), ErrorCodes.User.ChangePasswordFailed);
                return (false, errors);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", userId);
            errors.Add(nameof(dto.NewPassword), ErrorCodes.User.ChangePasswordFailed);
            return (false, errors);
        }
    }

    // Helper method to extract userId from context
    private int? GetCurrentUserId()
    {
        string? userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;

        if (int.TryParse(userIdClaim, out int userId))
        {
            return userId;
        }

        return null;
    }

    public async Task<(bool success, AvatarDto? data, Dictionary<string, string>? errors)> GetCurrentUserAvatarAsync(CancellationToken cancellationToken)
    {
        int? userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return (false, null, new Dictionary<string, string> { { "User", ErrorCodes.Common.Unauthorized } });
        }

        AvatarDto avatar = await GetAvatarAsync(userId.Value, cancellationToken);
        return (true, avatar, null);
    }

    public async Task<(bool success, AvatarDto? data, Dictionary<string, string>? errors)> UpdateCurrentUserAvatarAsync(IFormFile file, CancellationToken cancellationToken)
    {
        int? userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return (false, null, new Dictionary<string, string> { { "User", ErrorCodes.Common.Unauthorized } });
        }

        return await UpdateAvatarAsync(userId.Value, file, cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> DeleteCurrentUserAvatarAsync(CancellationToken cancellationToken)
    {
        int? userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return (false, new Dictionary<string, string> { { "User", ErrorCodes.Common.Unauthorized } });
        }

        return await DeleteAvatarAsync(userId.Value, cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateCurrentUserProfileAsync(UpdateUserProfileDto dto, CancellationToken cancellationToken)
    {
        int? userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return (false, new Dictionary<string, string> { { "User", ErrorCodes.Common.Unauthorized } });
        }

        return await UpdateProfileAsync(userId.Value, dto, cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> ChangeCurrentUserEmailAsync(ChangeEmailDto dto, CancellationToken cancellationToken)
    {
        int? userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return (false, new Dictionary<string, string> { { "User", ErrorCodes.Common.Unauthorized } });
        }

        return await ChangeEmailAsync(userId.Value, dto, cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> ChangeCurrentUserPasswordAsync(ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        int? userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return (false, new Dictionary<string, string> { { "User", ErrorCodes.Common.Unauthorized } });
        }

        return await ChangePasswordAsync(userId.Value, dto, cancellationToken);
    }

    public async Task<List<UserListDto>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
        return await _userRepository.GetAllUsersWithRolesAsync(cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateUserStatusAsync(
        int userId, bool isActive, CancellationToken cancellationToken)
    {
        User? user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return (false, new Dictionary<string, string> { { nameof(userId), ErrorCodes.User.UserNotFound } });
        }

        user.IsActive = isActive;
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> DeleteUserAsync(
        int userId, CancellationToken cancellationToken)
    {
        bool deleted = await _userRepository.DeleteAsync(userId, cancellationToken);
        if (!deleted)
        {
            return (false, new Dictionary<string, string> { { nameof(userId), ErrorCodes.User.UserNotFound } });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return (true, null);
    }
}

