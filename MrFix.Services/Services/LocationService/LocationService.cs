namespace MrFix.Services.Services.LocationService;

using System.Collections.Generic;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Location;
using MrFix.Repositories_.Repositories.LocationRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using MrFix.Shared.Models.Tables;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LocationService(ILocationRepository locationRepository, IUnitOfWork unitOfWork)
    {
        _locationRepository = locationRepository;
        _unitOfWork = unitOfWork;
    }

    #region District

    public async Task<PaginatedResponse<DistrictDto>> GetDistrictsAsync(PaginatedRequest request, CancellationToken cancellationToken)
    {
        (List<District> items, int totalCount) = await _locationRepository.GetDistrictsAsync(
            request.Page, request.PageSize, request.Search, cancellationToken);

        return new PaginatedResponse<DistrictDto>
        {
            Items = items.Select(x => new DistrictDto(x)).ToList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<DistrictDto?> GetDistrictByIdAsync(int districtId, CancellationToken cancellationToken)
    {
        var district = await _locationRepository.GetDistrictByIdAsync(districtId, cancellationToken);
        return district != null ? new DistrictDto(district) : null;
    }

    public async Task<(bool success, DistrictDto? data, Dictionary<string, string>? errors)> TryUpsertDistrictAsync(
        int? districtId, UpsertDistrictDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            bool codeExists = await _locationRepository.DistrictCodeExistsAsync(request.Code, districtId, cancellationToken);
            if (codeExists)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                errors.Add(nameof(request.Code), ErrorCodes.Location.DistrictCodeExists);
                return (false, null, errors);
            }

            var result = districtId != null
                ? await _locationRepository.UpdateDistrictAsync(districtId.Value, request, currentUserId, cancellationToken)
                : await _locationRepository.AddDistrictAsync(request, currentUserId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, new DistrictDto(result), null);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteDistrictAsync(int districtId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        try
        {
            if (!await _locationRepository.DeleteDistrictAsync(districtId, cancellationToken))
            {
                errors.Add(nameof(districtId), ErrorCodes.Location.DistrictDeleteFailed);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch (Exception)
        {
            errors.Add(nameof(districtId), ErrorCodes.Location.DistrictDeleteFailed);
            return (false, errors);
        }
    }

    #endregion

    #region Locality

    public async Task<PaginatedResponse<LocalityDto>> GetLocalitiesAsync(int districtId, PaginatedRequest request, CancellationToken cancellationToken)
    {
        (List<Locality> items, int totalCount) = await _locationRepository.GetLocalitiesAsync(
            districtId, request.Page, request.PageSize, request.Search, cancellationToken);

        return new PaginatedResponse<LocalityDto>
        {
            Items = items.Select(x => new LocalityDto(x)).ToList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<LocalityDto?> GetLocalityByIdAsync(int localityId, CancellationToken cancellationToken)
    {
        var locality = await _locationRepository.GetLocalityByIdAsync(localityId, cancellationToken);
        return locality != null ? new LocalityDto(locality) : null;
    }

    public async Task<(bool success, LocalityDto? data, Dictionary<string, string>? errors)> TryUpsertLocalityAsync(
        int? localityId, UpsertLocalityDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            bool districtExists = await _locationRepository.DistrictExistsAsync(request.DistrictId, cancellationToken);
            if (!districtExists)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                errors.Add(nameof(request.DistrictId), ErrorCodes.Location.DistrictNotFound);
                return (false, null, errors);
            }

            var result = localityId != null
                ? await _locationRepository.UpdateLocalityAsync(localityId.Value, request, currentUserId, cancellationToken)
                : await _locationRepository.AddLocalityAsync(request, currentUserId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, new LocalityDto(result), null);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteLocalityAsync(int localityId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        try
        {
            if (!await _locationRepository.DeleteLocalityAsync(localityId, cancellationToken))
            {
                errors.Add(nameof(localityId), ErrorCodes.Location.LocalityDeleteFailed);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch (Exception)
        {
            errors.Add(nameof(localityId), ErrorCodes.Location.LocalityDeleteFailed);
            return (false, errors);
        }
    }

    #endregion
}

