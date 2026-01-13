namespace MrFix.Services.Services.QuoteResponseService;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Common;
using MrFix.Shared.Models.Dto.Quote;

public interface IQuoteResponseService
{
    Task<GetQuoteResponseDto?> GetByIdAsync(int quoteResponseId, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetQuoteResponseDto>> GetByJobRequestAsync(int jobRequestId, int page, int pageSize, CancellationToken cancellationToken);
    Task<PaginatedResponse<GetQuoteResponseDto>> GetMyQuotesAsync(int userId, int page, int pageSize, CancellationToken cancellationToken);
    Task<(bool success, GetQuoteResponseDto? data, Dictionary<string, string>? errors)> CreateAsync(int userId, CreateQuoteResponseDto dto, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> UpdateStatusAsync(int quoteResponseId, int userId, QuoteStatus status, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> AcceptQuoteAsync(int quoteResponseId, int userId, CancellationToken cancellationToken);
}








