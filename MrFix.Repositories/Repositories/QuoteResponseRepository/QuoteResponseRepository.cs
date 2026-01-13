namespace MrFix.Repositories_.Repositories.QuoteResponseRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Quote;
using MrFix.Shared.Models.Tables;

public class QuoteResponseRepository(ApplicationDbContext dbContext) : IQuoteResponseRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<GetQuoteResponseDto?> GetByIdAsync(int quoteResponseId, CancellationToken cancellationToken)
    {
        QuoteResponse? quoteResponse = await _dbContext.QuoteResponses
            .AsNoTracking()
            .Include(qr => qr.JobRequest)
            .Include(qr => qr.ProfessionalProfile)
                .ThenInclude(pp => pp.User)
            .FirstOrDefaultAsync(qr => qr.QuoteResponseId == quoteResponseId, cancellationToken);

        if (quoteResponse == null)
        {
            return null;
        }

        return new GetQuoteResponseDto
        {
            QuoteResponseId = quoteResponse.QuoteResponseId,
            JobRequestId = quoteResponse.JobRequestId,
            JobTitle = quoteResponse.JobRequest.Title,
            ProfessionalProfileId = quoteResponse.ProfessionalProfileId,
            ProfessionalName = quoteResponse.ProfessionalProfile.User.FullName,
            ProfessionalAvatarUrl = quoteResponse.ProfessionalProfile.User.AvatarStorageReference,
            ProfessionalIsVerified = quoteResponse.ProfessionalProfile.IsVerified,
            ProfessionalRating = quoteResponse.ProfessionalProfile.AverageRating,
            ProfessionalReviews = quoteResponse.ProfessionalProfile.TotalReviews,
            Price = quoteResponse.Price,
            Currency = quoteResponse.Currency,
            Description = quoteResponse.Description,
            EstimatedDuration = quoteResponse.EstimatedDuration,
            IncludedMaterials = quoteResponse.IncludedMaterials,
            Status = quoteResponse.Status.ToString(),
            ValidUntil = quoteResponse.ValidUntil,
            CreatedAtUtc = quoteResponse.CreatedAtUtc
        };
    }

    public async Task<PaginatedResponse<GetQuoteResponseDto>> GetByJobRequestAsync(int jobRequestId, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<QuoteResponse> query = _dbContext.QuoteResponses
            .AsNoTracking()
            .Include(qr => qr.JobRequest)
            .Include(qr => qr.ProfessionalProfile)
                .ThenInclude(pp => pp.User)
            .Where(qr => qr.JobRequestId == jobRequestId)
            .OrderByDescending(qr => qr.CreatedAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<QuoteResponse> quoteResponses = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        List<GetQuoteResponseDto> items = quoteResponses.Select(qr => new GetQuoteResponseDto
        {
            QuoteResponseId = qr.QuoteResponseId,
            JobRequestId = qr.JobRequestId,
            JobTitle = qr.JobRequest.Title,
            ProfessionalProfileId = qr.ProfessionalProfileId,
            ProfessionalName = qr.ProfessionalProfile.User.FullName,
            ProfessionalAvatarUrl = qr.ProfessionalProfile.User.AvatarStorageReference,
            ProfessionalIsVerified = qr.ProfessionalProfile.IsVerified,
            ProfessionalRating = qr.ProfessionalProfile.AverageRating,
            ProfessionalReviews = qr.ProfessionalProfile.TotalReviews,
            Price = qr.Price,
            Currency = qr.Currency,
            Description = qr.Description,
            EstimatedDuration = qr.EstimatedDuration,
            IncludedMaterials = qr.IncludedMaterials,
            Status = qr.Status.ToString(),
            ValidUntil = qr.ValidUntil,
            CreatedAtUtc = qr.CreatedAtUtc
        }).ToList();

        return new PaginatedResponse<GetQuoteResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PaginatedResponse<GetQuoteResponseDto>> GetByProfessionalAsync(int professionalProfileId, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<QuoteResponse> query = _dbContext.QuoteResponses
            .AsNoTracking()
            .Include(qr => qr.JobRequest)
            .Include(qr => qr.ProfessionalProfile)
                .ThenInclude(pp => pp.User)
            .Where(qr => qr.ProfessionalProfileId == professionalProfileId)
            .OrderByDescending(qr => qr.CreatedAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<QuoteResponse> quoteResponses = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        List<GetQuoteResponseDto> items = quoteResponses.Select(qr => new GetQuoteResponseDto
        {
            QuoteResponseId = qr.QuoteResponseId,
            JobRequestId = qr.JobRequestId,
            JobTitle = qr.JobRequest.Title,
            ProfessionalProfileId = qr.ProfessionalProfileId,
            ProfessionalName = qr.ProfessionalProfile.User.FullName,
            ProfessionalAvatarUrl = qr.ProfessionalProfile.User.AvatarStorageReference,
            ProfessionalIsVerified = qr.ProfessionalProfile.IsVerified,
            ProfessionalRating = qr.ProfessionalProfile.AverageRating,
            ProfessionalReviews = qr.ProfessionalProfile.TotalReviews,
            Price = qr.Price,
            Currency = qr.Currency,
            Description = qr.Description,
            EstimatedDuration = qr.EstimatedDuration,
            IncludedMaterials = qr.IncludedMaterials,
            Status = qr.Status.ToString(),
            ValidUntil = qr.ValidUntil,
            CreatedAtUtc = qr.CreatedAtUtc
        }).ToList();

        return new PaginatedResponse<GetQuoteResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<QuoteResponse> CreateAsync(int professionalProfileId, CreateQuoteResponseDto dto, CancellationToken cancellationToken)
    {
        QuoteResponse quoteResponse = new QuoteResponse
        {
            JobRequestId = dto.JobRequestId,
            ProfessionalProfileId = professionalProfileId,
            Price = dto.Price,
            Currency = "MDL",
            Description = dto.Description,
            EstimatedDuration = dto.EstimatedDuration,
            IncludedMaterials = dto.IncludedMaterials,
            Status = QuoteStatus.Pending,
            ValidUntil = dto.ValidUntil,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.QuoteResponses.AddAsync(quoteResponse, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        return quoteResponse;
    }

    public async Task<bool> UpdateStatusAsync(int quoteResponseId, QuoteStatus status, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.QuoteResponses
            .Where(qr => qr.QuoteResponseId == quoteResponseId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(qr => qr.Status, status)
                .SetProperty(qr => qr.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> HasAlreadyQuotedAsync(int professionalProfileId, int jobRequestId, CancellationToken cancellationToken)
    {
        return await _dbContext.QuoteResponses
            .AnyAsync(qr => qr.ProfessionalProfileId == professionalProfileId && qr.JobRequestId == jobRequestId, cancellationToken);
    }
}
