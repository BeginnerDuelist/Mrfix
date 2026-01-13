namespace MrFix.Services.Services.FavoriteService;

using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Favorite;
using MrFix.Repositories_.Repositories.FavoriteRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;

public class FavoriteService(IFavoriteRepository favoriteRepository, IUnitOfWork unitOfWork) : IFavoriteService
{
    private readonly IFavoriteRepository _favoriteRepository = favoriteRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<PaginatedResponse<GetFavoriteDto>> GetUserFavoritesAsync(int userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _favoriteRepository.GetUserFavoritesAsync(userId, page, pageSize, cancellationToken);
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> AddFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
                        
            bool added = await _favoriteRepository.AddFavoriteAsync(userId, professionalProfileId, cancellationToken);
            if (!added)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return (false, new Dictionary<string, string> { { nameof(professionalProfileId), ErrorCodes.Favorite.AlreadyExists } });
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, null);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, new Dictionary<string, string> { { nameof(professionalProfileId), ErrorCodes.Favorite.AddFailed } });
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> RemoveFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
                bool removed = await _favoriteRepository.RemoveFavoriteAsync(userId, professionalProfileId, cancellationToken);
                
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (removed, null);
           
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, new Dictionary<string, string> { { nameof(professionalProfileId), ErrorCodes.Favorite.RemoveFailed } });
        }
    }

    public async Task<bool> IsFavoriteAsync(int userId, int professionalProfileId, CancellationToken cancellationToken)
    {
        return await _favoriteRepository.IsFavoriteAsync(userId, professionalProfileId, cancellationToken);
    }
}




