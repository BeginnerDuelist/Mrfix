namespace MrFix.Services.Services.QuoteResponseService;

using MrFix.Shared.Constants;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.JobRequest;
using MrFix.Shared.Models.Dto.Quote;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.JobRequestRepository;
using MrFix.Repositories_.Repositories.ProfessionalRepository;
using MrFix.Repositories_.Repositories.QuoteResponseRepository;
using MrFix.Services.Services.UsageLimitService;
using Microsoft.Extensions.Logging;

public class QuoteResponseService(
    IQuoteResponseRepository quoteResponseRepository,
    IProfessionalRepository professionalRepository,
    IJobRequestRepository jobRequestRepository,
    IUsageLimitService usageLimitService,
    ILogger<QuoteResponseService> logger) : IQuoteResponseService
{
    private readonly IQuoteResponseRepository _quoteResponseRepository = quoteResponseRepository;
    private readonly IProfessionalRepository _professionalRepository = professionalRepository;
    private readonly IJobRequestRepository _jobRequestRepository = jobRequestRepository;
    private readonly IUsageLimitService _usageLimitService = usageLimitService;
    private readonly ILogger<QuoteResponseService> _logger = logger;

    public async Task<GetQuoteResponseDto?> GetByIdAsync(int quoteResponseId, CancellationToken cancellationToken)
    {
        return await _quoteResponseRepository.GetByIdAsync(quoteResponseId, cancellationToken);
    }

    public async Task<PaginatedResponse<GetQuoteResponseDto>> GetByJobRequestAsync(int jobRequestId, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _quoteResponseRepository.GetByJobRequestAsync(jobRequestId, page, pageSize, cancellationToken);
    }

    public async Task<PaginatedResponse<GetQuoteResponseDto>> GetMyQuotesAsync(int userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        ProfessionalProfile? profile = await _professionalRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            return new PaginatedResponse<GetQuoteResponseDto>
            {
                Items = new List<GetQuoteResponseDto>(),
                TotalCount = 0,
                Page = page,
                PageSize = pageSize,
            };
        }

        return await _quoteResponseRepository.GetByProfessionalAsync(profile.ProfessionalProfileId, page, pageSize, cancellationToken);
    }

    public async Task<(bool success, GetQuoteResponseDto? data, Dictionary<string, string>? errors)> CreateAsync(
        int userId, CreateQuoteResponseDto dto, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Check usage limits
            var (canPerform, errorMessage) = await _usageLimitService.CanPerformActionAsync(
                userId, 
                UsageLimitType.QuotesPerMonth, 
                cancellationToken);

            if (!canPerform)
            {
                errors.Add("limit", errorMessage ?? "Limită atinsă");
                return (false, null, errors);
            }

            // Get professional profile
            ProfessionalProfile? profile = await _professionalRepository.GetByUserIdAsync(userId, cancellationToken);
            if (profile == null)
            {
                errors.Add(nameof(userId), ErrorCodes.Professional.ProfessionalProfileRequired);
                return (false, null, errors);
            }

            // Check if already quoted
            bool alreadyQuoted = await _quoteResponseRepository.HasAlreadyQuotedAsync(profile.ProfessionalProfileId, dto.JobRequestId, cancellationToken);
            if (alreadyQuoted)
            {
                errors.Add(nameof(dto.JobRequestId), ErrorCodes.QuoteResponse.AlreadyQuoted);
                return (false, null, errors);
            }

            // Check if job request is open
            GetJobRequestDto? jobRequest = await _jobRequestRepository.GetByIdAsync(dto.JobRequestId, cancellationToken);
            if (jobRequest == null || jobRequest.Status != JobUrgency.ThisMonth)
            {
                errors.Add(nameof(dto.JobRequestId), ErrorCodes.JobRequest.NotAcceptingQuotes);
                return (false, null, errors);
            }

            QuoteResponse quoteResponse = await _quoteResponseRepository.CreateAsync(profile.ProfessionalProfileId, dto, cancellationToken);
            
            // Increment usage
            await _usageLimitService.IncrementUsageAsync(userId, UsageLimitType.QuotesPerMonth, cancellationToken);
            
            GetQuoteResponseDto? result = await _quoteResponseRepository.GetByIdAsync(quoteResponse.QuoteResponseId, cancellationToken);

            return (true, result, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating quote response for user {UserId}", userId);
            errors.Add(nameof(dto.JobRequestId), ErrorCodes.QuoteResponse.SubmitFailed);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> UpdateStatusAsync(
        int quoteResponseId, int userId, QuoteStatus status, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Verify ownership (professional can withdraw)
            GetQuoteResponseDto? quote = await _quoteResponseRepository.GetByIdAsync(quoteResponseId, cancellationToken);
            if (quote == null)
            {
                errors.Add(nameof(quoteResponseId), ErrorCodes.QuoteResponse.QuoteNotFound);
                return (false, errors);
            }

            ProfessionalProfile? profile = await _professionalRepository.GetByUserIdAsync(userId, cancellationToken);
            if (profile == null || profile.ProfessionalProfileId != quote.ProfessionalProfileId)
            {
                errors.Add(nameof(userId), ErrorCodes.QuoteResponse.OnlyOwnQuotes);
                return (false, errors);
            }

            bool success = await _quoteResponseRepository.UpdateStatusAsync(quoteResponseId, status, cancellationToken);
            return (success, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating quote status {QuoteResponseId}", quoteResponseId);
            errors.Add(nameof(UpdateQuoteResponseStatusDto.Status), ErrorCodes.QuoteResponse.UpdateFailed);
            return (false, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> AcceptQuoteAsync(
        int quoteResponseId, int userId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            // Get quote
            GetQuoteResponseDto? quote = await _quoteResponseRepository.GetByIdAsync(quoteResponseId, cancellationToken);
            if (quote == null)
            {
                errors.Add(nameof(quoteResponseId), ErrorCodes.QuoteResponse.QuoteNotFound);
                return (false, errors);
            }

            // Verify job request ownership
            GetJobRequestDto? jobRequest = await _jobRequestRepository.GetByIdAsync(quote.JobRequestId, cancellationToken);
            if (jobRequest == null || jobRequest.UserId != userId)
            {
                errors.Add(nameof(userId), ErrorCodes.Common.Forbidden);
                return (false, errors);
            }

            // Accept this quote
            await _quoteResponseRepository.UpdateStatusAsync(quoteResponseId, QuoteStatus.Accepted, cancellationToken);

            // Update job request status to InProgress
            await _jobRequestRepository.UpdateStatusAsync(quote.JobRequestId, JobRequestStatus.InProgress, cancellationToken);

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting quote {QuoteResponseId}", quoteResponseId);
            errors.Add(nameof(quoteResponseId), ErrorCodes.QuoteResponse.AcceptFailed);
            return (false, errors);
        }
    }
}

