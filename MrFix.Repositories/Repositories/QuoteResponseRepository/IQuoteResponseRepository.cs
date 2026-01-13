namespace MrFix.Repositories_.Repositories.QuoteResponseRepository;

using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Quote;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Enums;

public interface IQuoteResponseRepository
{
    Task<GetQuoteResponseDto?> GetByIdAsync(int quoteResponseId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetQuoteResponseDto>> GetByJobRequestAsync(int jobRequestId, int page, int pageSize, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetQuoteResponseDto>> GetByProfessionalAsync(int professionalProfileId, int page, int pageSize, CancellationToken cancellationToken);
    Task<QuoteResponse> CreateAsync(int professionalProfileId, CreateQuoteResponseDto dto, CancellationToken cancellationToken);
    Task<bool> UpdateStatusAsync(int quoteResponseId, QuoteStatus status, CancellationToken cancellationToken);
    Task<bool> HasAlreadyQuotedAsync(int professionalProfileId, int jobRequestId, CancellationToken cancellationToken);
}








