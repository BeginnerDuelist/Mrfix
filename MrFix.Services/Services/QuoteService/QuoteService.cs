namespace MrFix.Services.Services.QuoteService;

using System.Collections.Generic;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Quotes;
using MrFix.Repositories_.Repositories.QuoteRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;

public class QuoteService : IQuoteService
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public QuoteService(IQuoteRepository quoteRepository, IUnitOfWork unitOfWork)
    {
        _quoteRepository = quoteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<QuoteDto>> GetAllQuotesAsync(CancellationToken cancellationToken)
    {
        return (await _quoteRepository.GetAllQuotesAsync(cancellationToken))
            .Select(x => new QuoteDto(x))
            .ToList();
    }

    public async Task<QuoteDto?> GetQuoteByIdAsync(int quoteId, CancellationToken cancellationToken)
    {
        var quote = await _quoteRepository.GetQuoteByIdAsync(quoteId, cancellationToken);
        return quote != null ? new QuoteDto(quote) : null;
    }

    public async Task<(bool success, QuoteDto? data, Dictionary<string, string>? errors)> TryUpsertQuoteAsync(
        CreateQuoteDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var result = await _quoteRepository.AddQuoteAsync(request, "Pending", currentUserId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, new QuoteDto(result), null);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            errors.Add("Quote", ErrorCodes.Common.NotFound);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, QuoteDto? data, Dictionary<string, string>? errors)> TryUpdateQuoteStatusAsync(
        int quoteId, UpdateQuoteStatusDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var result = await _quoteRepository.UpdateQuoteStatusAsync(quoteId, request.Status, currentUserId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, new QuoteDto(result), null);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            errors.Add("Status", ErrorCodes.Common.NotFound);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteQuoteAsync(int quoteId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        try
        {
            if (!await _quoteRepository.DeleteQuoteAsync(quoteId, cancellationToken))
            {
                errors.Add(nameof(quoteId), ErrorCodes.Quote.DeleteFailed);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch (Exception)
        {
            errors.Add(nameof(quoteId), ErrorCodes.Quote.DeleteFailed);
            return (false, errors);
        }
    }

    public async Task<QuoteAddressDto?> GetQuoteAddressByQuoteIdAsync(int quoteId, CancellationToken cancellationToken)
    {
        var quoteAddress = await _quoteRepository.GetQuoteAddressByQuoteIdAsync(quoteId, cancellationToken);
        return quoteAddress != null ? new QuoteAddressDto(quoteAddress) : null;
    }

    public async Task<(bool success, QuoteAddressDto? data, Dictionary<string, string>? errors)> TryUpsertQuoteAddressAsync(
        int quoteId, int? quoteAddressId, UpsertQuoteAddressDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var result = quoteAddressId != null
                ? await _quoteRepository.UpdateQuoteAddressAsync(quoteAddressId.Value, quoteId, request, currentUserId, cancellationToken)
                : await _quoteRepository.AddQuoteAddressAsync(quoteId, request, currentUserId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return (true, new QuoteAddressDto(result), null);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteQuoteAddressAsync(int quoteAddressId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        try
        {
            if (!await _quoteRepository.DeleteQuoteAddressAsync(quoteAddressId, cancellationToken))
            {
                errors.Add(nameof(quoteAddressId), ErrorCodes.Quote.AddressDeleteFailed);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch (Exception)
        {
            errors.Add(nameof(quoteAddressId), ErrorCodes.Quote.AddressDeleteFailed);
            return (false, errors);
        }
    }
}
