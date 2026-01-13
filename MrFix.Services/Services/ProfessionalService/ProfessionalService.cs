namespace MrFix.Services.Services.ProfessionalService;

using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Professional;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.ProfessionalRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Shared.Enums;
using Microsoft.Extensions.Logging;

public class ProfessionalService(
    IProfessionalRepository professionalRepository,
    IRoleRepository roleRepository,
    ILogger<ProfessionalService> logger) : IProfessionalService
{
    private readonly IProfessionalRepository _professionalRepository = professionalRepository;
    private readonly IRoleRepository _roleRepository = roleRepository;
    private readonly ILogger<ProfessionalService> _logger = logger;

    public async Task<GetProfessionalProfileDto?> GetByIdAsync(int professionalProfileId, CancellationToken cancellationToken)
    {
        return await _professionalRepository.GetByIdAsync(professionalProfileId, cancellationToken);
    }

    public async Task<GetProfessionalProfileDto?> GetCurrentUserProfileAsync(int userId, CancellationToken cancellationToken)
    {
        ProfessionalProfile? profile = await _professionalRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            return null;
        }

        return await _professionalRepository.GetByIdAsync(profile.ProfessionalProfileId, cancellationToken);
    }

    public async Task<PaginatedResponse<GetProfessionalProfileDto>> SearchAsync(ProfessionalSearchDto search, CancellationToken cancellationToken)
    {
        return await _professionalRepository.SearchAsync(search, cancellationToken);
    }

    public async Task<(bool success, GetProfessionalProfileDto? data, Dictionary<string, string>? errors)> CreateOrUpdateProfileAsync(
        int userId, ProfessionalProfileDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            ProfessionalProfile? existingProfile = await _professionalRepository.GetByUserIdAsync(userId, cancellationToken);
            ProfessionalProfile profile;

            if (existingProfile == null)
            {
                // Create new profile
                profile = await _professionalRepository.CreateAsync(userId, dto, cancellationToken);

                // Add Professional role to user
                Role? professionalRole = await _roleRepository.GetByNameAsync(RoleNames.Professional, cancellationToken);
                if (professionalRole != null)
                {
                    bool hasRole = await _roleRepository.UserHasRoleAsync(userId, RoleNames.Professional, cancellationToken);
                    if (!hasRole)
                    {
                        await _roleRepository.AddUserRoleAsync(userId, professionalRole.RoleId, cancellationToken);
                    }
                }
            }
            else
            {
                // Update existing profile
                profile = await _professionalRepository.UpdateAsync(existingProfile.ProfessionalProfileId, dto, cancellationToken);
            }

            // Update services
            if (dto.CategoryIds.Count > 0)
            {
                await _professionalRepository.UpdateServicesAsync(profile.ProfessionalProfileId, dto.CategoryIds, cancellationToken);
            }

            // Update service areas
            if (dto.ServiceAreas.Count > 0)
            {
                await _professionalRepository.UpdateServiceAreasAsync(profile.ProfessionalProfileId, dto.ServiceAreas, cancellationToken);
            }

            GetProfessionalProfileDto? result = await _professionalRepository.GetByIdAsync(profile.ProfessionalProfileId, cancellationToken);
            return (true, result, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating/updating professional profile for user {UserId}", userId);
            errors.Add(nameof(dto.Bio), ErrorCodes.Professional.SaveFailed);
            return (false, null, errors);
        }
    }
}

