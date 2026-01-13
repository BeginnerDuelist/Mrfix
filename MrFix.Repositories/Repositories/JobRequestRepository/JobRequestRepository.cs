namespace MrFix.Repositories_.Repositories.JobRequestRepository;

using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.JobRequest;
using MrFix.Shared.Models.Tables;

public class JobRequestRepository(ApplicationDbContext dbContext) : IJobRequestRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<GetJobRequestDto?> GetByIdAsync(int jobRequestId, CancellationToken cancellationToken)
    {
        JobRequest? jobRequest = await _dbContext.JobRequests
            .AsNoTracking()
            .Include(jr => jr.User)
            .Include(jr => jr.Category)
            .Include(jr => jr.District)
            .Include(jr => jr.Locality)
            .Include(jr => jr.Attachments)
            .FirstOrDefaultAsync(jr => jr.JobRequestId == jobRequestId, cancellationToken);

        if (jobRequest == null)
        {
            return null;
        }

        return new GetJobRequestDto
        {
            JobRequestId = jobRequest.JobRequestId,
            UserId = jobRequest.UserId,
            UserName = jobRequest.User.FullName,
            CategoryId = jobRequest.CategoryId,
            CategoryNameRo = jobRequest.Category.NameRo,
            CategoryNameRu = jobRequest.Category.NameRu,
            CategoryIcon = jobRequest.Category.Icon,
            Title = jobRequest.Title,
            Description = jobRequest.Description,
            DistrictId = jobRequest.DistrictId,
            DistrictName = jobRequest.District.Name,
            LocalityId = jobRequest.LocalityId,
            LocalityName = jobRequest.Locality != null ? jobRequest.Locality.Name : string.Empty,
            Address = jobRequest.Address,
            Budget = jobRequest.Budget,
            Urgency = jobRequest.Urgency,
            PreferredDate = jobRequest.PreferredDate,
            Status = jobRequest.Urgency, // Note: DTO has Status as JobUrgency, but table has Status as JobRequestStatus
            CreatedAtUtc = jobRequest.CreatedAtUtc,
            QuotesCount = await _dbContext.QuoteResponses.CountAsync(qr => qr.JobRequestId == jobRequestId, cancellationToken),
            Attachments = jobRequest.Attachments.Select(a => new GetJobRequestAttachmentDto
            {
                JobRequestAttachmentId = a.JobRequestAttachmentId,
                FileName = a.FileName,
                StorageReference = a.StorageReference,
                FileType = a.FileType
            }).ToList()
        };
    }

    public async Task<PaginatedResponse<GetJobRequestDto>> SearchAsync(JobRequestSearchDto search, CancellationToken cancellationToken)
    {
        IQueryable<JobRequest> query = _dbContext.JobRequests
            .AsNoTracking()
            .Include(jr => jr.User)
            .Include(jr => jr.Category)
            .Include(jr => jr.District)
            .Include(jr => jr.Locality)
            .Include(jr => jr.Attachments);

        if (search.CategoryId.HasValue)
        {
            query = query.Where(jr => jr.CategoryId == search.CategoryId.Value);
        }

        if (search.DistrictId.HasValue)
        {
            query = query.Where(jr => jr.DistrictId == search.DistrictId.Value);
        }

        if (search.Status.HasValue)
        {
            query = query.Where(jr => jr.Status == search.Status.Value);
        }

        query = query.OrderByDescending(jr => jr.CreatedAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);

        List<JobRequest> jobRequests = await query
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync(cancellationToken);

        List<GetJobRequestDto> items = jobRequests.Select(async jr => new GetJobRequestDto
        {
            JobRequestId = jr.JobRequestId,
            UserId = jr.UserId,
            UserName = jr.User.FullName,
            CategoryId = jr.CategoryId,
            CategoryNameRo = jr.Category.NameRo,
            CategoryNameRu = jr.Category.NameRu,
            CategoryIcon = jr.Category.Icon,
            Title = jr.Title,
            Description = jr.Description,
            DistrictId = jr.DistrictId,
            DistrictName = jr.District.Name,
            LocalityId = jr.LocalityId,
            LocalityName = jr.Locality != null ? jr.Locality.Name : string.Empty,
            Address = jr.Address,
            Budget = jr.Budget,
            Urgency = jr.Urgency,
            PreferredDate = jr.PreferredDate,
            Status = jr.Urgency,
            CreatedAtUtc = jr.CreatedAtUtc,
            QuotesCount = await _dbContext.QuoteResponses.CountAsync(qr => qr.JobRequestId == jr.JobRequestId, cancellationToken),
            Attachments = jr.Attachments.Select(a => new GetJobRequestAttachmentDto
            {
                JobRequestAttachmentId = a.JobRequestAttachmentId,
                FileName = a.FileName,
                StorageReference = a.StorageReference,
                FileType = a.FileType
            }).ToList()
        }).Select(t => t.Result).ToList();

        return new PaginatedResponse<GetJobRequestDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = search.Page,
            PageSize = search.PageSize
        };
    }

    public async Task<PaginatedResponse<GetJobRequestDto>> GetUserJobRequestsAsync(int userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<JobRequest> query = _dbContext.JobRequests
            .AsNoTracking()
            .Include(jr => jr.User)
            .Include(jr => jr.Category)
            .Include(jr => jr.District)
            .Include(jr => jr.Locality)
            .Include(jr => jr.Attachments)
            .Where(jr => jr.UserId == userId)
            .OrderByDescending(jr => jr.CreatedAtUtc);

        int totalCount = await query.CountAsync(cancellationToken);
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        List<JobRequest> jobRequests = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        List<GetJobRequestDto> items = jobRequests.Select(async jr => new GetJobRequestDto
        {
            JobRequestId = jr.JobRequestId,
            UserId = jr.UserId,
            UserName = jr.User.FullName,
            CategoryId = jr.CategoryId,
            CategoryNameRo = jr.Category.NameRo,
            CategoryNameRu = jr.Category.NameRu,
            CategoryIcon = jr.Category.Icon,
            Title = jr.Title,
            Description = jr.Description,
            DistrictId = jr.DistrictId,
            DistrictName = jr.District.Name,
            LocalityId = jr.LocalityId,
            LocalityName = jr.Locality != null ? jr.Locality.Name : string.Empty,
            Address = jr.Address,
            Budget = jr.Budget,
            Urgency = jr.Urgency,
            PreferredDate = jr.PreferredDate,
            Status = jr.Urgency,
            CreatedAtUtc = jr.CreatedAtUtc,
            QuotesCount = await _dbContext.QuoteResponses.CountAsync(qr => qr.JobRequestId == jr.JobRequestId, cancellationToken),
            Attachments = jr.Attachments.Select(a => new GetJobRequestAttachmentDto
            {
                JobRequestAttachmentId = a.JobRequestAttachmentId,
                FileName = a.FileName,
                StorageReference = a.StorageReference,
                FileType = a.FileType
            }).ToList()
        }).Select(t => t.Result).ToList();

        return new PaginatedResponse<GetJobRequestDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<JobRequest> CreateAsync(int userId, CreateJobRequestDto dto, CancellationToken cancellationToken)
    {
        JobRequest jobRequest = new JobRequest
        {
            UserId = userId,
            CategoryId = dto.CategoryId,
            Title = dto.Title,
            Description = dto.Description,
            DistrictId = dto.DistrictId,
            LocalityId = dto.LocalityId,
            Address = dto.Address,
            Budget = dto.Budget,
            Urgency = dto.Urgency,
            PreferredDate = dto.PreferredDate,
            Status = JobRequestStatus.Open,
            CreatedBy = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.JobRequests.AddAsync(jobRequest, cancellationToken);
        // Note: SaveChangesAsync should be called by UnitOfWork in the service layer
        return jobRequest;
    }

    public async Task<bool> UpdateStatusAsync(int jobRequestId, JobRequestStatus status, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.JobRequests
            .Where(jr => jr.JobRequestId == jobRequestId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(jr => jr.Status, status)
                .SetProperty(jr => jr.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int jobRequestId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.JobRequests
            .Where(jr => jr.JobRequestId == jobRequestId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }
}
