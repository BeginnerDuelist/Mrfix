namespace MrFix.Repositories_.Repositories.LocationRepository;

using MrFix.Shared.Models.Dto.Location;
using MrFix.Shared.Models.Tables;

public interface ILocationRepository
{
    Task<(List<District> items, int totalCount)> GetDistrictsAsync(int page, int pageSize, string? search, CancellationToken cancellationToken);

    Task<District?> GetDistrictByIdAsync(int districtId, CancellationToken cancellationToken);

    Task<bool> DistrictCodeExistsAsync(string code, int? excludeDistrictId, CancellationToken cancellationToken);

    Task<District> AddDistrictAsync(UpsertDistrictDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<District?> UpdateDistrictAsync(int districtId, UpsertDistrictDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<bool> DeleteDistrictAsync(int districtId, CancellationToken cancellationToken);

    Task<(List<Locality> items, int totalCount)> GetLocalitiesAsync(int districtId, int page, int pageSize, string? search, CancellationToken cancellationToken);

    Task<Locality?> GetLocalityByIdAsync(int localityId, CancellationToken cancellationToken);

    Task<bool> DistrictExistsAsync(int districtId, CancellationToken cancellationToken);

    Task<Locality> AddLocalityAsync(UpsertLocalityDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<Locality?> UpdateLocalityAsync(int localityId, UpsertLocalityDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<bool> DeleteLocalityAsync(int localityId, CancellationToken cancellationToken);
}
