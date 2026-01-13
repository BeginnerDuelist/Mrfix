namespace MrFix.Repositories_.Repositories.LocationRepository;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MrFix.Repositories_.Data;
using MrFix.Repositories_.Repositories;
using MrFix.Shared.Models.Dto.Location;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class LocationRepository(ApplicationDbContext dbContext, ICacheService cache) : BaseRepository(cache), ILocationRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private const string DistrictsCacheKey = "Districts_All";
    private const string LocalitiesCacheKeyPrefix = "Localities_District_";

    #region Districts

    private async Task<List<District>> _retrieveAllDistrictsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Districts
            .AsNoTracking()
            .Include(d => d.UpdatedByUser)
            .Include(d => d.CreatedByUser)
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<District> items, int totalCount)> GetDistrictsAsync(int page, int pageSize, string? search, CancellationToken cancellationToken)
    {
        IQueryable<District> query = _dbContext.Districts
            .AsNoTracking()
            .Include(d => d.UpdatedByUser)
            .Include(d => d.CreatedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchLower = search.ToLower();
            query = query.Where(d => d.Name.ToLower().Contains(searchLower) || d.Code.ToLower().Contains(searchLower));
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<District> items = await query
            .OrderBy(d => d.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<District?> GetDistrictByIdAsync(int districtId, CancellationToken cancellationToken)
    {
        // Try to get from cache first
        List<District> cachedDistricts = await GetCachedOrAddAsync(DistrictsCacheKey, () => _retrieveAllDistrictsAsync(cancellationToken));
        District? district = cachedDistricts.FirstOrDefault(d => d.DistrictId == districtId);
        
        if (district != null)
        {
            return district;
        }

        // If not found in cache, query directly
        return await _dbContext.Districts
            .AsNoTracking()
            .Include(d => d.UpdatedByUser)
            .Include(d => d.CreatedByUser)
            .FirstOrDefaultAsync(d => d.DistrictId == districtId, cancellationToken);
    }

    public async Task<bool> DistrictCodeExistsAsync(string code, int? excludeDistrictId, CancellationToken cancellationToken)
    {
        return await _dbContext.Districts.AnyAsync(
            d => d.Code == code && (!excludeDistrictId.HasValue || d.DistrictId != excludeDistrictId.Value),
            cancellationToken);
    }

    private async Task<District> _addDistrictInternalAsync(UpsertDistrictDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        EntityEntry<District> districtEntry = await _dbContext.Districts.AddAsync(new District(dto, currentUserId), cancellationToken);
        return districtEntry.Entity;
    }

    private async Task<District?> _updateDistrictInternalAsync(int districtId, UpsertDistrictDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Districts
            .Where(d => d.DistrictId == districtId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.Name, dto.Name)
                .SetProperty(d => d.Code, dto.Code)
                .SetProperty(d => d.UpdatedBy, currentUserId)
                .SetProperty(d => d.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (rowsAffected == 0)
        {
            return null;
        }

        return await GetDistrictByIdAsync(districtId, cancellationToken);
    }

    private async Task<bool> _deleteDistrictInternalAsync(int districtId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Districts
            .Where(d => d.DistrictId == districtId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<District> AddDistrictAsync(UpsertDistrictDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _addDistrictInternalAsync(dto, currentUserId, cancellationToken),
            DistrictsCacheKey);
    }

    public async Task<District?> UpdateDistrictAsync(int districtId, UpsertDistrictDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        District? result = await _updateDistrictInternalAsync(districtId, dto, currentUserId, cancellationToken);
        if (result != null)
        {
            await _cache.RemoveAsync(DistrictsCacheKey);
        }
        return result;
    }

    public Task<bool> DeleteDistrictAsync(int districtId, CancellationToken cancellationToken)
    {
        return TryDeleteAndClearCacheAsync(
            () => _deleteDistrictInternalAsync(districtId, cancellationToken),
            DistrictsCacheKey);
    }

    #endregion

    #region Localities

    private async Task<List<Locality>> _retrieveAllLocalitiesAsync(int districtId, CancellationToken cancellationToken)
    {
        return await _dbContext.Localities
            .AsNoTracking()
            .Include(l => l.District)
            .Include(l => l.UpdatedByUser)
            .Include(l => l.CreatedByUser)
            .Where(l => l.DistrictId == districtId)
            .OrderBy(l => l.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<Locality> items, int totalCount)> GetLocalitiesAsync(int districtId, int page, int pageSize, string? search, CancellationToken cancellationToken)
    {
        IQueryable<Locality> query = _dbContext.Localities
            .AsNoTracking()
            .Include(l => l.District)
            .Include(l => l.UpdatedByUser)
            .Include(l => l.CreatedByUser)
            .Where(l => l.DistrictId == districtId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchLower = search.ToLower();
            query = query.Where(l => l.Name.ToLower().Contains(searchLower));
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<Locality> items = await query
            .OrderBy(l => l.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Locality?> GetLocalityByIdAsync(int localityId, CancellationToken cancellationToken)
    {
        return await _dbContext.Localities
            .AsNoTracking()
            .Include(l => l.District)
            .Include(l => l.UpdatedByUser)
            .Include(l => l.CreatedByUser)
            .FirstOrDefaultAsync(l => l.LocalityId == localityId, cancellationToken);
    }

    public async Task<bool> DistrictExistsAsync(int districtId, CancellationToken cancellationToken)
    {
        return await _dbContext.Districts.AnyAsync(d => d.DistrictId == districtId, cancellationToken);
    }

    private async Task<Locality> _addLocalityInternalAsync(UpsertLocalityDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        EntityEntry<Locality> localityEntry = await _dbContext.Localities.AddAsync(new Locality(dto, currentUserId), cancellationToken);
        return localityEntry.Entity;
    }

    private async Task<Locality?> _updateLocalityInternalAsync(int localityId, UpsertLocalityDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Localities
            .Where(l => l.LocalityId == localityId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(l => l.DistrictId, dto.DistrictId)
                .SetProperty(l => l.Name, dto.Name)
                .SetProperty(l => l.Type, dto.Type)
                .SetProperty(l => l.UpdatedBy, currentUserId)
                .SetProperty(l => l.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (rowsAffected == 0)
        {
            return null;
        }

        return await GetLocalityByIdAsync(localityId, cancellationToken);
    }

    private async Task<bool> _deleteLocalityInternalAsync(int localityId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Localities
            .Where(l => l.LocalityId == localityId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<Locality> AddLocalityAsync(UpsertLocalityDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        string cacheKey = $"{LocalitiesCacheKeyPrefix}{dto.DistrictId}";
        return await TryUpdateAndClearCacheAsync(
            () => _addLocalityInternalAsync(dto, currentUserId, cancellationToken),
            cacheKey);
    }

    public async Task<Locality?> UpdateLocalityAsync(int localityId, UpsertLocalityDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        // Get old locality to clear its cache
        Locality? oldLocality = await GetLocalityByIdAsync(localityId, cancellationToken);
        string? oldCacheKey = oldLocality != null ? $"{LocalitiesCacheKeyPrefix}{oldLocality.DistrictId}" : null;
        string newCacheKey = $"{LocalitiesCacheKeyPrefix}{dto.DistrictId}";

        Locality? result = await _updateLocalityInternalAsync(localityId, dto, currentUserId, cancellationToken);

        if (result != null)
        {
            await _cache.RemoveAsync(newCacheKey);
            // Clear old cache if district changed
            if (oldCacheKey != null && oldCacheKey != newCacheKey)
            {
                await _cache.RemoveAsync(oldCacheKey);
            }
        }

        return result;
    }

    public async Task<bool> DeleteLocalityAsync(int localityId, CancellationToken cancellationToken)
    {
        Locality? locality = await GetLocalityByIdAsync(localityId, CancellationToken.None);
        string? cacheKey = locality != null ? $"{LocalitiesCacheKeyPrefix}{locality.DistrictId}" : null;

        bool result = await TryDeleteAndClearCacheAsync(
            () => _deleteLocalityInternalAsync(localityId, cancellationToken),
            cacheKey ?? $"{LocalitiesCacheKeyPrefix}0");

        return result;
    }

    #endregion
}
