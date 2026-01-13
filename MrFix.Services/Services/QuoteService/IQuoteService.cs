namespace MrFix.Services.Services.QuoteService;

using System.Collections.Generic;
using MrFix.Shared.Models.Dto.Quotes;

public interface IQuoteService
{
    Task<List<QuoteDto>> GetAllQuotesAsync(CancellationToken cancellationToken);

    Task<QuoteDto?> GetQuoteByIdAsync(int quoteId, CancellationToken cancellationToken);

    Task<(bool success, QuoteDto? data, Dictionary<string, string>? errors)> TryUpsertQuoteAsync(
        CreateQuoteDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, QuoteDto? data, Dictionary<string, string>? errors)> TryUpdateQuoteStatusAsync(
        int quoteId, UpdateQuoteStatusDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteQuoteAsync(int quoteId, CancellationToken cancellationToken);

    Task<QuoteAddressDto?> GetQuoteAddressByQuoteIdAsync(int quoteId, CancellationToken cancellationToken);

    Task<(bool success, QuoteAddressDto? data, Dictionary<string, string>? errors)> TryUpsertQuoteAddressAsync(
        int quoteId, int? quoteAddressId, UpsertQuoteAddressDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteQuoteAddressAsync(int quoteAddressId, CancellationToken cancellationToken);
}
