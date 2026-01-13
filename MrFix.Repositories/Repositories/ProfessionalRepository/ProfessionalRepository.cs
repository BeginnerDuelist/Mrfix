namespace MrFix.Repositories_.Repositories.ProfessionalRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Professional;
using MrFix.Shared.Models.Tables;

public class ProfessionalRepository(ApplicationDbContext dbContext) : IProfessionalRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<ProfessionalProfile?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        return await _dbContext.ProfessionalProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task<GetProfessionalProfileDto?> GetByIdAsync(int professionalProfileId, CancellationToken cancellationToken)
    {
        ProfessionalProfile? profile = await _dbContext.ProfessionalProfiles
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.ProfessionalServices)
                .ThenInclude(ps => ps.Category)
            .Include(p => p.ServiceAreas)
                .ThenInclude(sa => sa.District)
            .Include(p => p.ServiceAreas)
                .ThenInclude(sa => sa.Locality)
            .FirstOrDefaultAsync(p => p.ProfessionalProfileId == professionalProfileId, cancellationToken);

        if (profile == null)
        {
            return null;
        }

        return new GetProfessionalProfileDto
        {
            ProfessionalProfileId = profile.ProfessionalProfileId,
            UserId = profile.UserId,
            FullName = profile.User.FullName,
            AvatarUrl = profile.User.AvatarStorageReference,
            Bio = profile.Bio,
            ExperienceYears = profile.ExperienceYears,
            HourlyRate = profile.HourlyRate,
            IsVerified = profile.IsVerified,
            VerifiedAt = profile.VerifiedAt,
            TotalJobsCompleted = profile.TotalJobsCompleted,
            AverageRating = profile.AverageRating,
            TotalReviews = profile.TotalReviews,
            ResponseTime = profile.ResponseTime,
            CreatedAtUtc = profile.CreatedAtUtc,
            Services = profile.ProfessionalServices.Select(ps => new GetCategorySimpleDto
            {
                CategoryId = ps.Category.CategoryId,
                NameRo = ps.Category.NameRo,
                NameRu = ps.Category.NameRu,
                Icon = ps.Category.Icon
            }).ToList(),
            ServiceAreas = profile.ServiceAreas.Select(sa => new GetServiceAreaDto
            {
                ServiceAreaId = sa.ServiceAreaId,
                DistrictId = sa.DistrictId,
                DistrictName = sa.District.Name,
                LocalityId = sa.LocalityId,
                LocalityName = sa.Locality != null ? sa.Locality.Name : null
            }).ToList()
        };
    }

    public async Task<PaginatedResponse<GetProfessionalProfileDto>> SearchAsync(ProfessionalSearchDto search, CancellationToken cancellationToken)
    {
        IQueryable<ProfessionalProfile> query = _dbContext.ProfessionalProfiles
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.ProfessionalServices)
                .ThenInclude(ps => ps.Category)
            .Include(p => p.ServiceAreas)
                .ThenInclude(sa => sa.District)
            .Include(p => p.ServiceAreas)
                .ThenInclude(sa => sa.Locality)
            .Where(p => p.User != null);

        if (search.CategoryId.HasValue)
        {
            query = query.Where(p => p.ProfessionalServices.Any(ps => ps.CategoryId == search.CategoryId.Value));
        }

        if (search.DistrictId.HasValue)
        {
            query = query.Where(p => p.ServiceAreas.Any(sa => sa.DistrictId == search.DistrictId.Value));
        }

        if (search.LocalityId.HasValue)
        {
            query = query.Where(p => p.ServiceAreas.Any(sa => sa.LocalityId == search.LocalityId.Value));
        }

        if (search.IsVerified.HasValue)
        {
            query = query.Where(p => p.IsVerified == search.IsVerified.Value);
        }

        if (search.MinRating.HasValue)
        {
            query = query.Where(p => p.AverageRating >= search.MinRating.Value);
        }

        // Apply sorting
        query = search.SortBy?.ToLower() switch
        {
            "rating" => query.OrderByDescending(p => p.AverageRating),
            "reviews" => query.OrderByDescending(p => p.TotalReviews),
            "experience" => query.OrderByDescending(p => p.ExperienceYears ?? 0),
            _ => query.OrderByDescending(p => p.CreatedAtUtc)
        };

        int totalCount = await query.CountAsync(cancellationToken);
        int totalPages = (int)Math.Ceiling(totalCount / (double)search.PageSize);

        List<ProfessionalProfile> profiles = await query
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync(cancellationToken);

        List<GetProfessionalProfileDto> items = profiles.Select(p => new GetProfessionalProfileDto
        {
            ProfessionalProfileId = p.ProfessionalProfileId,
            UserId = p.UserId,
            FullName = p.User.FullName,
            AvatarUrl = p.User.AvatarStorageReference,
            Bio = p.Bio,
            ExperienceYears = p.ExperienceYears,
            HourlyRate = p.HourlyRate,
            IsVerified = p.IsVerified,
            VerifiedAt = p.VerifiedAt,
            TotalJobsCompleted = p.TotalJobsCompleted,
            AverageRating = p.AverageRating,
            TotalReviews = p.TotalReviews,
            ResponseTime = p.ResponseTime,
            CreatedAtUtc = p.CreatedAtUtc,
            Services = p.ProfessionalServices.Select(ps => new GetCategorySimpleDto
            {
                CategoryId = ps.Category.CategoryId,
                NameRo = ps.Category.NameRo,
                NameRu = ps.Category.NameRu,
                Icon = ps.Category.Icon
            }).ToList(),
            ServiceAreas = p.ServiceAreas.Select(sa => new GetServiceAreaDto
            {
                ServiceAreaId = sa.ServiceAreaId,
                DistrictId = sa.DistrictId,
                DistrictName = sa.District.Name,
                LocalityId = sa.LocalityId,
                LocalityName = sa.Locality != null ? sa.Locality.Name : null
            }).ToList()
        }).ToList();

        return new PaginatedResponse<GetProfessionalProfileDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = search.Page,
            PageSize = search.PageSize
        };
    }

    public async Task<ProfessionalProfile> CreateAsync(int userId, ProfessionalProfileDto dto, CancellationToken cancellationToken)
    {
        ProfessionalProfile profile = new ProfessionalProfile
        {
            UserId = userId,
            Bio = dto.Bio,
            ExperienceYears = dto.ExperienceYears,
            HourlyRate = dto.HourlyRate,
            ResponseTime = dto.ResponseTime,
            CreatedBy = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.ProfessionalProfiles.AddAsync(profile, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        return profile;
    }

    public async Task<ProfessionalProfile?> UpdateAsync(int professionalProfileId, ProfessionalProfileDto dto, CancellationToken cancellationToken)
    {
        ProfessionalProfile? profile = await _dbContext.ProfessionalProfiles
            .FirstOrDefaultAsync(p => p.ProfessionalProfileId == professionalProfileId, cancellationToken);

        if (profile == null)
        {
            return null;
        }

        profile.Bio = dto.Bio;
        profile.ExperienceYears = dto.ExperienceYears;
        profile.HourlyRate = dto.HourlyRate;
        profile.ResponseTime = dto.ResponseTime;
        profile.UpdatedBy = profile.UserId; // Assuming current user
        profile.UpdatedAtUtc = DateTime.UtcNow;

        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        return profile;
    }

    public async Task UpdateServicesAsync(int professionalProfileId, List<int> categoryIds, CancellationToken cancellationToken)
    {
        // Remove existing services
        List<ProfessionalService> existingServices = await _dbContext.ProfessionalServices
            .Where(ps => ps.ProfessionalProfileId == professionalProfileId)
            .ToListAsync(cancellationToken);

        _dbContext.ProfessionalServices.RemoveRange(existingServices);

        // Add new services
        List<ProfessionalService> newServices = categoryIds.Select(categoryId => new ProfessionalService
        {
            ProfessionalProfileId = professionalProfileId,
            CategoryId = categoryId,
            CreatedAtUtc = DateTime.UtcNow
        }).ToList();

        await _dbContext.ProfessionalServices.AddRangeAsync(newServices, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
    }

    public async Task UpdateServiceAreasAsync(int professionalProfileId, List<ServiceAreaDto> serviceAreas, CancellationToken cancellationToken)
    {
        // Remove existing service areas
        List<ServiceArea> existingAreas = await _dbContext.ServiceAreas
            .Where(sa => sa.ProfessionalProfileId == professionalProfileId)
            .ToListAsync(cancellationToken);

        _dbContext.ServiceAreas.RemoveRange(existingAreas);

        // Add new service areas
        List<ServiceArea> newAreas = serviceAreas.Select(sa => new ServiceArea
        {
            ProfessionalProfileId = professionalProfileId,
            DistrictId = sa.DistrictId,
            LocalityId = sa.LocalityId,
            CreatedAtUtc = DateTime.UtcNow
        }).ToList();

        await _dbContext.ServiceAreas.AddRangeAsync(newAreas, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
    }
}
