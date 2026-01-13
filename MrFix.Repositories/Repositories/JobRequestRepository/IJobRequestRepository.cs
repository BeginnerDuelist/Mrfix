namespace MrFix.Repositories_.Repositories.JobRequestRepository;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.JobRequest;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Enums;

public interface IJobRequestRepository
{
    Task<GetJobRequestDto?> GetByIdAsync(int jobRequestId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetJobRequestDto>> SearchAsync(JobRequestSearchDto search, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetJobRequestDto>> GetUserJobRequestsAsync(int userId, int page, int pageSize, CancellationToken cancellationToken);
    Task<JobRequest> CreateAsync(int userId, CreateJobRequestDto dto, CancellationToken cancellationToken);
    Task<bool> UpdateStatusAsync(int jobRequestId, JobRequestStatus status, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int jobRequestId, CancellationToken cancellationToken);
}








