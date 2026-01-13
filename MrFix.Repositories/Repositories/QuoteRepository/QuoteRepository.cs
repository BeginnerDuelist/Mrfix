namespace MrFix.Repositories_.Repositories.QuoteRepository;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MrFix.Repositories_.Data;
using MrFix.Repositories_.Repositories;
using MrFix.Shared.Models.Dto.Quotes;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class QuoteRepository(ApplicationDbContext dbContext, ICacheService cache) : BaseRepository(cache), IQuoteRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private const string QuotesCacheKey = "Quotes_All";
    private const string QuoteAddressesCacheKeyPrefix = "QuoteAddresses_Quote_";

    #region Quotes

    private async Task<List<Quote>> _retrieveQuotesAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Quotes
            .AsNoTracking()
            .Include(q => q.UpdatedByUser)
            .Include(q => q.CreatedByUser)
            .OrderByDescending(q => q.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Quote>> GetAllQuotesAsync(CancellationToken cancellationToken)
    {
        return GetCachedOrAddAsync(QuotesCacheKey, () => _retrieveQuotesAsync(cancellationToken));
    }

    public async Task<Quote?> GetQuoteByIdAsync(int quoteId, CancellationToken cancellationToken)
    {
        // Try to get from cache first
        List<Quote> cachedQuotes = await GetAllQuotesAsync(cancellationToken);
        Quote? quote = cachedQuotes.FirstOrDefault(q => q.QuoteId == quoteId);
        
        if (quote != null)
        {
            return quote;
        }

        // If not found in cache, query directly
        return await _dbContext.Quotes
            .AsNoTracking()
            .Include(q => q.UpdatedByUser)
            .Include(q => q.CreatedByUser)
            .FirstOrDefaultAsync(q => q.QuoteId == quoteId, cancellationToken);
    }

    private async Task<Quote> _addQuoteInternalAsync(CreateQuoteDto dto, string status, int? currentUserId, CancellationToken cancellationToken)
    {
        EntityEntry<Quote> quoteEntry = await _dbContext.Quotes.AddAsync(new Quote(dto, status, currentUserId), cancellationToken);
        return quoteEntry.Entity;
    }

    private async Task<Quote?> _updateQuoteStatusInternalAsync(int quoteId, string status, int? currentUserId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Quotes
            .Where(q => q.QuoteId == quoteId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(q => q.Status, status)
                .SetProperty(q => q.UpdatedBy, currentUserId)
                .SetProperty(q => q.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (rowsAffected == 0)
        {
            return null;
        }

        return await GetQuoteByIdAsync(quoteId, cancellationToken);
    }

    private async Task<bool> _deleteQuoteInternalAsync(int quoteId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Quotes
            .Where(q => q.QuoteId == quoteId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<Quote> AddQuoteAsync(CreateQuoteDto dto, string status, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _addQuoteInternalAsync(dto, status, currentUserId, cancellationToken),
            QuotesCacheKey);
    }

    public async Task<Quote?> UpdateQuoteStatusAsync(int quoteId, string status, int? currentUserId, CancellationToken cancellationToken)
    {
        Quote? result = await _updateQuoteStatusInternalAsync(quoteId, status, currentUserId, cancellationToken);
        if (result != null)
        {
            await _cache.RemoveAsync(QuotesCacheKey);
        }
        return result;
    }

    public Task<bool> DeleteQuoteAsync(int quoteId, CancellationToken cancellationToken)
    {
        return TryDeleteAndClearCacheAsync(
            () => _deleteQuoteInternalAsync(quoteId, cancellationToken),
            QuotesCacheKey);
    }

    #endregion

    #region QuoteAddresses

    private async Task<QuoteAddress?> _retrieveQuoteAddressAsync(int quoteId, CancellationToken cancellationToken)
    {
        return await _dbContext.QuoteAddresses
            .AsNoTracking()
            .Include(qa => qa.Locality)
                .ThenInclude(l => l.District)
            .Include(qa => qa.UpdatedByUser)
            .Include(qa => qa.CreatedByUser)
            .FirstOrDefaultAsync(qa => qa.QuoteId == quoteId, cancellationToken);
    }

    public async Task<QuoteAddress?> GetQuoteAddressByQuoteIdAsync(int quoteId, CancellationToken cancellationToken)
    {
        string cacheKey = $"{QuoteAddressesCacheKeyPrefix}{quoteId}";
        return await GetCachedOrAddAsync(cacheKey, () => _retrieveQuoteAddressAsync(quoteId, cancellationToken));
    }

    private async Task<QuoteAddress> _addQuoteAddressInternalAsync(int quoteId, UpsertQuoteAddressDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        EntityEntry<QuoteAddress> addressEntry = await _dbContext.QuoteAddresses.AddAsync(new QuoteAddress(quoteId, dto, currentUserId), cancellationToken);
        return addressEntry.Entity;
    }

    private async Task<QuoteAddress?> _updateQuoteAddressInternalAsync(int quoteAddressId, int quoteId, UpsertQuoteAddressDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.QuoteAddresses
            .Where(qa => qa.QuoteAddressId == quoteAddressId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(qa => qa.LocalityId, dto.LocalityId)
                .SetProperty(qa => qa.Street, dto.Street)
                .SetProperty(qa => qa.StreetNumber, dto.StreetNumber)
                .SetProperty(qa => qa.Building, dto.Building)
                .SetProperty(qa => qa.Entrance, dto.Entrance)
                .SetProperty(qa => qa.Apartment, dto.Apartment)
                .SetProperty(qa => qa.UpdatedBy, currentUserId)
                .SetProperty(qa => qa.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (rowsAffected == 0)
        {
            return null;
        }

        return await GetQuoteAddressByQuoteIdAsync(quoteId, cancellationToken);
    }

    private async Task<bool> _deleteQuoteAddressInternalAsync(int quoteAddressId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.QuoteAddresses
            .Where(qa => qa.QuoteAddressId == quoteAddressId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<QuoteAddress> AddQuoteAddressAsync(int quoteId, UpsertQuoteAddressDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        string cacheKey = $"{QuoteAddressesCacheKeyPrefix}{quoteId}";
        return await TryUpdateAndClearCacheAsync(
            () => _addQuoteAddressInternalAsync(quoteId, dto, currentUserId, cancellationToken),
            cacheKey);
    }

    public async Task<QuoteAddress?> UpdateQuoteAddressAsync(int quoteAddressId, int quoteId, UpsertQuoteAddressDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        string cacheKey = $"{QuoteAddressesCacheKeyPrefix}{quoteId}";
        QuoteAddress? result = await _updateQuoteAddressInternalAsync(quoteAddressId, quoteId, dto, currentUserId, cancellationToken);
        if (result != null)
        {
            await _cache.RemoveAsync(cacheKey);
        }
        return result;
    }

    public async Task<bool> DeleteQuoteAddressAsync(int quoteAddressId, CancellationToken cancellationToken)
    {
        // Get quote address to find quoteId for cache key
        QuoteAddress? quoteAddress = await _dbContext.QuoteAddresses
            .AsNoTracking()
            .FirstOrDefaultAsync(qa => qa.QuoteAddressId == quoteAddressId, cancellationToken);
        
        string cacheKey = quoteAddress != null 
            ? $"{QuoteAddressesCacheKeyPrefix}{quoteAddress.QuoteId}" 
            : $"{QuoteAddressesCacheKeyPrefix}0";

        return await TryDeleteAndClearCacheAsync(
            () => _deleteQuoteAddressInternalAsync(quoteAddressId, cancellationToken),
            cacheKey);
    }

    #endregion
}
