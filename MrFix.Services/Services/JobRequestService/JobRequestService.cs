namespace MrFix.Services.Services.JobRequestService;

using MrFix.Shared.Constants;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.JobRequest;
using MrFix.Repositories_.Repositories.JobRequestRepository;
using MrFix.Services.Services.UsageLimitService;
using Microsoft.Extensions.Logging;

public class JobRequestService(
    IJobRequestRepository jobRequestRepository,
    IUsageLimitService usageLimitService,
    ILogger<JobRequestService> logger) : IJobRequestService
{
    private readonly IJobRequestRepository _jobRequestRepository = jobRequestRepository;
    private readonly IUsageLimitService _usageLimitService = usageLimitService;
    private readonly ILogger<JobRequestService> _logger = logger;

    public async Task<GetJobRequestDto?> GetByIdAsync(int jobRequestId, CancellationToken cancellationToken)
    {
        return await _jobRequestRepository.GetByIdAsync(jobRequestId, cancellationToken);
    }

    public async Task<PaginatedResponse<GetJobRequestDto>> SearchAsync(JobRequestSearchDto search, CancellationToken cancellationToken)
    {
        return await _jobRequestRepository.SearchAsync(search, cancellationToken);
    }

    public async Task<PaginatedResponse<GetJobRequestDto>> GetUserJobRequestsAsync(int userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _jobRequestRepository.GetUserJobRequestsAsync(userId, page, pageSize, cancellationToken);
    }

    public async Task<(bool success, GetJobRequestDto? data, Dictionary<string, string>? errors)> CreateAsync(
        int userId, CreateJobRequestDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Check usage limits
            var (canPerform, errorMessage) = await _usageLimitService.CanPerformActionAsync(
                userId, 
                UsageLimitType.JobRequestsPerMonth, 
                cancellationToken);

            if (!canPerform)
            {
                errors.Add("limit", errorMessage ?? "Limită atinsă");
                return (false, null, errors);
            }

            var jobRequest = await _jobRequestRepository.CreateAsync(userId, dto, cancellationToken);
            
            // Increment usage
            await _usageLimitService.IncrementUsageAsync(userId, UsageLimitType.JobRequestsPerMonth, cancellationToken);
            
            var result = await _jobRequestRepository.GetByIdAsync(jobRequest.JobRequestId, cancellationToken);
            
            return (true, result, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating job request for user {UserId}", userId);
            errors.Add(nameof(dto.Title), ErrorCodes.JobRequest.CreateFailed);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateStatusAsync(
        int jobRequestId, int userId, JobRequestStatus status, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Verify ownership
            GetJobRequestDto? jobRequest = await _jobRequestRepository.GetByIdAsync(jobRequestId, cancellationToken);
            if (jobRequest == null)
            {
                errors.Add(nameof(jobRequestId), ErrorCodes.JobRequest.JobRequestNotFound);
                return (false, errors);
            }

            if (jobRequest.UserId != userId)
            {
                errors.Add(nameof(userId), ErrorCodes.JobRequest.PermissionDenied);
                return (false, errors);
            }

            bool success = await _jobRequestRepository.UpdateStatusAsync(jobRequestId, status, cancellationToken);
            if (!success)
            {
                errors.Add("Status", ErrorCodes.JobRequest.UpdateFailed);
                return (false, errors);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating job request status {JobRequestId}", jobRequestId);
            errors.Add("Status", ErrorCodes.JobRequest.UpdateFailed);
            return (false, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> DeleteAsync(
        int jobRequestId, int userId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Verify ownership
            GetJobRequestDto? jobRequest = await _jobRequestRepository.GetByIdAsync(jobRequestId, cancellationToken);
            if (jobRequest == null)
            {
                errors.Add(nameof(jobRequestId), ErrorCodes.JobRequest.JobRequestNotFound);
                return (false, errors);
            }

            if (jobRequest.UserId != userId)
            {
                errors.Add(nameof(userId), ErrorCodes.JobRequest.PermissionDenied);
                return (false, errors);
            }

            bool success = await _jobRequestRepository.DeleteAsync(jobRequestId, cancellationToken);
            if (!success)
            {
                errors.Add(nameof(jobRequestId), ErrorCodes.JobRequest.DeleteFailed);
                return (false, errors);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting job request {JobRequestId}", jobRequestId);
            errors.Add(nameof(jobRequestId), ErrorCodes.JobRequest.DeleteFailed);
            return (false, errors);
        }
    }
}
