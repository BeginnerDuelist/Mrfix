namespace MrFix.Repositories_.Repositories.FAQRepository;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MrFix.Repositories_.Data;
using MrFix.Repositories_.Repositories;
using MrFix.Shared.Models.Dto.FAQ;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class FaqRepository(ApplicationDbContext dbContext, ICacheService cache) : BaseRepository(cache), IFaqRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private const string FaqsCacheKey = "FAQs_All";

    private async Task<List<FAQ>> _retrieveFaqsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.FAQs
            .AsNoTracking()
            .Include(f => f.UpdatedByUser)
            .Include(f => f.CreatedByUser)
            .OrderBy(f => f.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public Task<List<FAQ>> GetAllFaqsAsync(CancellationToken cancellationToken)
    {
        return GetCachedOrAddAsync(FaqsCacheKey, () => _retrieveFaqsAsync(cancellationToken));
    }

    public async Task<FAQ> GetFaqByIdAsync(int faqId, CancellationToken cancellationToken)
    {
        return (await GetAllFaqsAsync(cancellationToken))
            .FirstOrDefault(f => f.FaqId == faqId);
    }

    private async Task<FAQ> _updateFaqInternalAsync(int faqId, UpsertFaqDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.FAQs
            .Where(f => f.FaqId == faqId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(f => f.Question, dto.Question)
                .SetProperty(f => f.Answer, dto.Answer)
                .SetProperty(f => f.DisplayOrder, dto.DisplayOrder)
                .SetProperty(f => f.UpdatedBy, currentUserId)
                .SetProperty(f => f.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        return await GetFaqByIdAsync(faqId, cancellationToken);
    }

    private async Task<FAQ> _addFaqInternalAsync(UpsertFaqDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        EntityEntry<FAQ> faqEntry = await _dbContext.FAQs.AddAsync(new FAQ(dto, currentUserId), cancellationToken);
        
        return faqEntry.Entity;
    }

    private async Task<bool> _deleteFaqInternalAsync(int faqId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.FAQs
            .Where(f => f.FaqId == faqId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<FAQ> UpdateFaqAsync(int faqId, UpsertFaqDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _updateFaqInternalAsync(faqId, dto, currentUserId, cancellationToken),
            FaqsCacheKey);
    }

    public async Task<FAQ> AddFaqAsync(UpsertFaqDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _addFaqInternalAsync(dto, currentUserId, cancellationToken),
            FaqsCacheKey);
    }

    public Task<bool> DeleteFaqAsync(int faqId, CancellationToken cancellationToken)
    {
        return TryDeleteAndClearCacheAsync(
            () => _deleteFaqInternalAsync(faqId, cancellationToken),
            FaqsCacheKey);
    }
}
