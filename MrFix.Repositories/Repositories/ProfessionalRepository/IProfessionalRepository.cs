namespace MrFix.Repositories_.Repositories.ProfessionalRepository;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Professional;
using MrFix.Shared.Models.Tables;

public interface IProfessionalRepository
{
    Task<ProfessionalProfile?> GetByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task<GetProfessionalProfileDto?> GetByIdAsync(int professionalProfileId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetProfessionalProfileDto>> SearchAsync(ProfessionalSearchDto search, CancellationToken cancellationToken);
    Task<ProfessionalProfile> CreateAsync(int userId, ProfessionalProfileDto dto, CancellationToken cancellationToken);
    Task<ProfessionalProfile?> UpdateAsync(int professionalProfileId, ProfessionalProfileDto dto, CancellationToken cancellationToken);
    Task UpdateServicesAsync(int professionalProfileId, List<int> categoryIds, CancellationToken cancellationToken);
    Task UpdateServiceAreasAsync(int professionalProfileId, List<ServiceAreaDto> serviceAreas, CancellationToken cancellationToken);
}








