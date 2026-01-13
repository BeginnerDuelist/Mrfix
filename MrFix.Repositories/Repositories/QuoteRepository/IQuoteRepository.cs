namespace MrFix.Repositories_.Repositories.QuoteRepository;

using MrFix.Shared.Models.Dto.Quotes;
using MrFix.Shared.Models.Tables;

public interface IQuoteRepository
{
    Task<List<Quote>> GetAllQuotesAsync(CancellationToken cancellationToken);

    Task<Quote?> GetQuoteByIdAsync(int quoteId, CancellationToken cancellationToken);

    Task<Quote> AddQuoteAsync(CreateQuoteDto dto, string status, int? currentUserId, CancellationToken cancellationToken);

    Task<Quote?> UpdateQuoteStatusAsync(int quoteId, string status, int? currentUserId, CancellationToken cancellationToken);

    Task<bool> DeleteQuoteAsync(int quoteId, CancellationToken cancellationToken);

    Task<QuoteAddress?> GetQuoteAddressByQuoteIdAsync(int quoteId, CancellationToken cancellationToken);

    Task<QuoteAddress> AddQuoteAddressAsync(int quoteId, UpsertQuoteAddressDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<QuoteAddress?> UpdateQuoteAddressAsync(int quoteAddressId, int quoteId, UpsertQuoteAddressDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<bool> DeleteQuoteAddressAsync(int quoteAddressId, CancellationToken cancellationToken);
}
