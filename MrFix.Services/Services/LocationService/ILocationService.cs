namespace MrFix.Services.Services.LocationService;

using System.Collections.Generic;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Location;

public interface ILocationService
{
    #region District
    Task<PaginatedResponse<DistrictDto>> GetDistrictsAsync(PaginatedRequest request, CancellationToken cancellationToken);

    Task<DistrictDto?> GetDistrictByIdAsync(int districtId, CancellationToken cancellationToken);

    Task<(bool success, DistrictDto? data, Dictionary<string, string>? errors)> TryUpsertDistrictAsync(
        int? districtId, UpsertDistrictDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteDistrictAsync(int districtId, CancellationToken cancellationToken);

    #endregion

    #region Locality
    Task<PaginatedResponse<LocalityDto>> GetLocalitiesAsync(int districtId, PaginatedRequest request, CancellationToken cancellationToken);

    Task<LocalityDto?> GetLocalityByIdAsync(int localityId, CancellationToken cancellationToken);

    Task<(bool success, LocalityDto? data, Dictionary<string, string>? errors)> TryUpsertLocalityAsync(
        int? localityId, UpsertLocalityDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteLocalityAsync(int localityId, CancellationToken cancellationToken);

    #endregion
}
