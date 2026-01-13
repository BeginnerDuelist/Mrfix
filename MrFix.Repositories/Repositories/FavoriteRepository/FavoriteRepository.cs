namespace MrFix.Repositories_.Repositories.FavoriteRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Favorite;
using MrFix.Shared.Models.Tables;

public class FavoriteRepository(ApplicationDbContext dbContext) : IFavoriteRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<PaginatedResponse<GetFavoriteDto>> GetUserFavoritesAsync(int userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<Favorite> query = _dbContext.Favorites
            .AsNoTracking()
            .Include(f => f.ProfessionalProfile)
                .ThenInclude(pp => pp.User)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<Favorite> favorites = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        List<GetFavoriteDto> items = favorites.Select(f => new GetFavoriteDto
        {
            FavoriteId = f.FavoriteId,
            ProfessionalProfileId = f.ProfessionalProfileId,
            ProfessionalName = f.ProfessionalProfile.User.FullName,
            ProfessionalAvatarUrl = f.ProfessionalProfile.User.AvatarStorageReference,
            IsVerified = f.ProfessionalProfile.IsVerified,
            Rating = f.ProfessionalProfile.AverageRating,
            TotalReviews = f.ProfessionalProfile.TotalReviews,
            CreatedAtUtc = f.CreatedAtUtc
        }).ToList();

        return new PaginatedResponse<GetFavoriteDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<bool> AddFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken)
    {
        bool alreadyExists = await _dbContext.Favorites
            .AnyAsync(f => f.UserId == userId && f.ProfessionalProfileId == professionalProfileId, cancellationToken);

        if (alreadyExists)
        {
            return false;
        }

        Favorite favorite = new Favorite
        {
            UserId = userId,
            ProfessionalProfileId = professionalProfileId,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.Favorites.AddAsync(favorite, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        return true;
    }

    public async Task<bool> RemoveFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Favorites
            .Where(f => f.UserId == userId && f.ProfessionalProfileId == professionalProfileId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> IsFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken)
    {
        return await _dbContext.Favorites
            .AnyAsync(f => f.UserId == userId && f.ProfessionalProfileId == professionalProfileId, cancellationToken);
    }
}
