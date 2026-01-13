namespace MrFix.Repositories_.Repositories.FAQRepository;

using MrFix.Shared.Models.Dto.FAQ;
using MrFix.Shared.Models.Tables;

public interface IFaqRepository
{
    Task<List<FAQ>> GetAllFaqsAsync(CancellationToken cancellationToken);
    Task<FAQ> GetFaqByIdAsync(int faqId, CancellationToken cancellationToken);
    Task<bool> DeleteFaqAsync(int faqId, CancellationToken cancellationToken);
    Task<FAQ> UpdateFaqAsync(int faqId, UpsertFaqDto dto, int? currentUserId, CancellationToken cancellationToken);
    Task<FAQ> AddFaqAsync(UpsertFaqDto dto, int? currentUserId, CancellationToken cancellationToken);
}

