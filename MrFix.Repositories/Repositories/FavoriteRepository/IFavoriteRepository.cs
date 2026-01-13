namespace MrFix.Repositories_.Repositories.FavoriteRepository;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Favorite;

public interface IFavoriteRepository
{
    Task<PaginatedResponse<GetFavoriteDto>> GetUserFavoritesAsync(int userId, int page, int pageSize, CancellationToken cancellationToken);
    Task<bool> AddFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken);
    Task<bool> RemoveFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken);
    Task<bool> IsFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken);
}








