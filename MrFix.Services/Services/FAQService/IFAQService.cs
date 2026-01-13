namespace MrFix.Services.Services.FAQService;

using System.Collections.Generic;
using MrFix.Shared.Models.Dto.FAQ;

public interface IFaqService
{
    Task<List<FaqDto>> GetAllFaqsAsync(CancellationToken cancellationToken);

    Task<FaqDto?> GetFaqByIdAsync(int faqId, CancellationToken cancellationToken);

    Task<(bool success, FaqDto? data, Dictionary<string, string>? errors)> UpsertFaqAsync(int? faqId, UpsertFaqDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteFaqAsync(int faqId, CancellationToken cancellationToken);
}
