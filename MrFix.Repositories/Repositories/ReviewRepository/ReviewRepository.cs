namespace MrFix.Repositories_.Repositories.ReviewRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Review;
using MrFix.Shared.Models.Tables;

public class ReviewRepository(ApplicationDbContext dbContext) : IReviewRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<GetReviewDto?> GetByIdAsync(int reviewId, CancellationToken cancellationToken)
    {
        Review? review = await _dbContext.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.ProfessionalProfile)
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.ReviewId == reviewId, cancellationToken);

        if (review == null)
        {
            return null;
        }

        int helpfulVotes = await _dbContext.ReviewHelpfulVotes
            .CountAsync(v => v.ReviewId == reviewId, cancellationToken);

        return new GetReviewDto
        {
            ReviewId = review.ReviewId,
            JobRequestId = review.JobRequestId,
            ProfessionalProfileId = review.ProfessionalProfileId,
            UserId = review.UserId,
            UserName = review.User.FullName,
            UserAvatarUrl = review.User.AvatarStorageReference,
            Rating = review.Rating,
            Title = review.Title,
            Comment = review.Comment,
            ProfessionalResponse = review.ProfessionalResponse,
            ProfessionalRespondedAt = review.ProfessionalRespondedAt,
            IsVerifiedPurchase = review.IsVerifiedPurchase,
            HelpfulVotes = helpfulVotes,
            Status = review.Status.ToString(),
            CreatedAtUtc = review.CreatedAtUtc,
            Attachments = review.Attachments.Select(a => new GetReviewAttachmentDto
            {
                ReviewAttachmentId = a.ReviewAttachmentId,
                StorageReference = a.StorageReference,
                FileName = a.FileName
            }).ToList()
        };
    }

    public async Task<PaginatedResponse<GetReviewDto>> GetByProfessionalAsync(int professionalProfileId, ReviewSearchDto search, CancellationToken cancellationToken)
    {
        IQueryable<Review> query = _dbContext.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.ProfessionalProfile)
            .Include(r => r.Attachments)
            .Where(r => r.ProfessionalProfileId == professionalProfileId);

        if (search.MinRating.HasValue)
        {
            query = query.Where(r => r.Rating >= search.MinRating.Value);
        }

        if (search.Status.HasValue)
        {
            query = query.Where(r => r.Status == search.Status.Value);
        }

        query = query.OrderByDescending(r => r.CreatedAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<Review> reviews = await query
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync(cancellationToken);

        List<int> reviewIds = reviews.Select(r => r.ReviewId).ToList();
        Dictionary<int, int> helpfulVotesDict = await _dbContext.ReviewHelpfulVotes
            .Where(v => reviewIds.Contains(v.ReviewId))
            .GroupBy(v => v.ReviewId)
            .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        List<GetReviewDto> items = reviews.Select(r => new GetReviewDto
        {
            ReviewId = r.ReviewId,
            JobRequestId = r.JobRequestId,
            ProfessionalProfileId = r.ProfessionalProfileId,
            UserId = r.UserId,
            UserName = r.User.FullName,
            UserAvatarUrl = r.User.AvatarStorageReference,
            Rating = r.Rating,
            Title = r.Title,
            Comment = r.Comment,
            ProfessionalResponse = r.ProfessionalResponse,
            ProfessionalRespondedAt = r.ProfessionalRespondedAt,
            IsVerifiedPurchase = r.IsVerifiedPurchase,
            HelpfulVotes = helpfulVotesDict.GetValueOrDefault(r.ReviewId, 0),
            Status = r.Status.ToString(),
            CreatedAtUtc = r.CreatedAtUtc,
            Attachments = r.Attachments.Select(a => new GetReviewAttachmentDto
            {
                ReviewAttachmentId = a.ReviewAttachmentId,
                StorageReference = a.StorageReference,
                FileName = a.FileName
            }).ToList()
        }).ToList();

        return new PaginatedResponse<GetReviewDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = search.Page,
            PageSize = search.PageSize
        };
    }

    public async Task<Review> CreateAsync(int userId, CreateReviewDto dto, List<(string storageReference, string fileName)> attachments, CancellationToken cancellationToken)
    {
        Review review = new Review
        {
            JobRequestId = dto.JobRequestId,
            ProfessionalProfileId = dto.ProfessionalProfileId,
            UserId = userId,
            Rating = dto.Rating,
            Title = dto.Title,
            Comment = dto.Comment,
            IsVerifiedPurchase = dto.JobRequestId.HasValue,
            Status = ReviewStatus.Pending,
            CreatedBy = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Add attachments using navigation property (EF will handle ReviewId automatically)
        if (attachments.Any())
        {
            List<ReviewAttachment> reviewAttachments = attachments.Select(a => new ReviewAttachment
            {
                StorageReference = a.storageReference,
                FileName = a.fileName,
                CreatedBy = userId,
                CreatedAtUtc = DateTime.UtcNow,
                Review = review // Use navigation property instead of ReviewId
            }).ToList();

            review.Attachments = reviewAttachments;
        }

        await _dbContext.Reviews.AddAsync(review, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer

        return review;
    }

    public async Task<bool> AddProfessionalResponseAsync(int reviewId, string response, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Reviews
            .Where(r => r.ReviewId == reviewId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.ProfessionalResponse, response)
                .SetProperty(r => r.ProfessionalRespondedAt, DateTime.UtcNow)
                .SetProperty(r => r.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> VoteHelpfulAsync(int reviewId, int userId, CancellationToken cancellationToken)
    {
        bool alreadyVoted = await _dbContext.ReviewHelpfulVotes
            .AnyAsync(v => v.ReviewId == reviewId && v.UserId == userId, cancellationToken);

        if (alreadyVoted)
        {
            return false;
        }

        ReviewHelpfulVote vote = new ReviewHelpfulVote
        {
            ReviewId = reviewId,
            UserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.ReviewHelpfulVotes.AddAsync(vote, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer

        // Update helpful votes count on review
        await _dbContext.Reviews
            .Where(r => r.ReviewId == reviewId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.HelpfulVotes, r => r.HelpfulVotes + 1),
                cancellationToken);

        return true;
    }

    public async Task<bool> RemoveHelpfulVoteAsync(int reviewId, int userId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.ReviewHelpfulVotes
            .Where(v => v.ReviewId == reviewId && v.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);

        if (rowsAffected > 0)
        {
            // Update helpful votes count on review
            await _dbContext.Reviews
                .Where(r => r.ReviewId == reviewId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(r => r.HelpfulVotes, r => r.HelpfulVotes - 1),
                    cancellationToken);
        }

        return rowsAffected > 0;
    }

    public async Task UpdateProfessionalStatsAsync(int professionalProfileId, CancellationToken cancellationToken)
    {
        List<Review> reviews = await _dbContext.Reviews
            .Where(r => r.ProfessionalProfileId == professionalProfileId && r.Status == ReviewStatus.Approved)
            .ToListAsync(cancellationToken);

        if (!reviews.Any())
        {
            return;
        }

        decimal averageRating = (decimal)reviews.Average(r => r.Rating);
        int totalReviews = reviews.Count;

        await _dbContext.ProfessionalProfiles
            .Where(pp => pp.ProfessionalProfileId == professionalProfileId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(pp => pp.AverageRating, averageRating)
                .SetProperty(pp => pp.TotalReviews, totalReviews),
                cancellationToken);
    }
}
