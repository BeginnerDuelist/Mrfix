namespace MrFix.Services.Services.ProfessionalService;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Professional;

public interface IProfessionalService
{
    Task<GetProfessionalProfileDto?> GetByIdAsync(int professionalProfileId, CancellationToken cancellationToken);
    Task<GetProfessionalProfileDto?> GetCurrentUserProfileAsync(int userId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetProfessionalProfileDto>> SearchAsync(ProfessionalSearchDto search, CancellationToken cancellationToken);
    Task<(bool success, GetProfessionalProfileDto? data, Dictionary<string, string>? errors)> CreateOrUpdateProfileAsync(int userId, ProfessionalProfileDto dto, CancellationToken cancellationToken);
}








