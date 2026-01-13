namespace MrFix.Services.Services.ReviewService;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Review;

public interface IReviewService
{
    Task<GetReviewDto?> GetByIdAsync(int reviewId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetReviewDto>> GetByProfessionalAsync(int professionalProfileId, ReviewSearchDto search, CancellationToken cancellationToken);
    Task<(bool success, GetReviewDto? data, Dictionary<string, string>? errors)> CreateAsync(int userId, CreateReviewDto dto, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> AddProfessionalResponseAsync(int reviewId, int userId, string response, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> VoteHelpfulAsync(int reviewId, int userId, CancellationToken cancellationToken);
}








