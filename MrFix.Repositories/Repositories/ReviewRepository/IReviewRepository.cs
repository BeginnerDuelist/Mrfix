namespace MrFix.Repositories_.Repositories.ReviewRepository;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Review;
using MrFix.Shared.Models.Tables;

public interface IReviewRepository
{
    Task<GetReviewDto?> GetByIdAsync(int reviewId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetReviewDto>> GetByProfessionalAsync(int professionalProfileId, ReviewSearchDto search, CancellationToken cancellationToken);
    Task<Review> CreateAsync(int userId, CreateReviewDto dto, List<(string storageReference, string fileName)> attachments, CancellationToken cancellationToken);
    Task<bool> AddProfessionalResponseAsync(int reviewId, string response, CancellationToken cancellationToken);
    Task<bool> VoteHelpfulAsync(int reviewId, int userId, CancellationToken cancellationToken);
    Task<bool> RemoveHelpfulVoteAsync(int reviewId, int userId, CancellationToken cancellationToken);
    Task UpdateProfessionalStatsAsync(int professionalProfileId, CancellationToken cancellationToken);
}



