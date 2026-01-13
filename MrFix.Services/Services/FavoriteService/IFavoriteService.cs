namespace MrFix.Services.Services.FavoriteService;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Favorite;

public interface IFavoriteService
{
    Task<PaginatedResponse<GetFavoriteDto>> GetUserFavoritesAsync(int userId, int page, int pageSize, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> AddFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> RemoveFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken);
    Task<bool> IsFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken);
}




