namespace MrFix.Services.Services.JobRequestService;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.JobRequest;
using MrFix.Shared.Enums;

public interface IJobRequestService
{
    Task<GetJobRequestDto?> GetByIdAsync(int jobRequestId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetJobRequestDto>> SearchAsync(JobRequestSearchDto search, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetJobRequestDto>> GetUserJobRequestsAsync(int userId, int page, int pageSize, CancellationToken cancellationToken);
    Task<(bool success, GetJobRequestDto? data, Dictionary<string, string>? errors)> CreateAsync(int userId, CreateJobRequestDto dto, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> UpdateStatusAsync(int jobRequestId, int userId, JobRequestStatus status, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> DeleteAsync(int jobRequestId, int userId, CancellationToken cancellationToken);
}








