namespace MrFix.Services.Services.FAQService;

using System.Collections.Generic;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.FAQ;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.FAQRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.Extensions.Logging;

public class FaqService : IFaqService
{
    private readonly IFaqRepository _faqRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FaqService> _logger;

    public FaqService(IFaqRepository faqRepository, IUnitOfWork unitOfWork, ILogger<FaqService> logger)
    {
        _faqRepository = faqRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<List<FaqDto>> GetAllFaqsAsync(CancellationToken cancellationToken)
    {
        return (await _faqRepository.GetAllFaqsAsync(cancellationToken))
            .Select(x => new FaqDto(x))
            .ToList();
    }

    public async Task<FaqDto?> GetFaqByIdAsync(int faqId, CancellationToken cancellationToken)
    {
        return new FaqDto(await _faqRepository.GetFaqByIdAsync(faqId, cancellationToken));
    }

    public async Task<(bool success, FaqDto? data, Dictionary<string, string>? errors)> UpsertFaqAsync(int? faqId, UpsertFaqDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            FAQ result = faqId != null
                ? await _faqRepository.UpdateFaqAsync(faqId.Value, request, currentUserId, cancellationToken)
                : await _faqRepository.AddFaqAsync(request, currentUserId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            if (result == null)
            {
                errors.Add(nameof(result), ErrorCodes.FAQ.UpsertFailed);
                return (false, null, errors);
            }

            return (true, new FaqDto(result), null);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            
            errors.Add(nameof(Exception), ErrorCodes.FAQ.UpsertFailed);
            
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteFaqAsync(int faqId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        try
        {
            if (!await _faqRepository.DeleteFaqAsync(faqId, cancellationToken))
            {
                errors.Add(nameof(faqId), ErrorCodes.FAQ.DeleteFailed);
                return (false, errors);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting FAQ {FaqId}", faqId);
            errors.Add(nameof(faqId), ErrorCodes.FAQ.DeleteFailed);
            return (false, errors);
        }
    }

    
}
