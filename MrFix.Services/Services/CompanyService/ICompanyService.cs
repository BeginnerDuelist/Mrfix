namespace MrFix.Services.Services.CompanyService;

using System.Collections.Generic;
using MrFix.Shared.Models.Dto.Companies;

public interface ICompanyService
{
    Task<List<CompanyDto>> GetAllCompaniesAsync(string? region, CancellationToken cancellationToken);

    Task<CompanyDto?> GetCompanyByIdAsync(int companyId, CancellationToken cancellationToken);

    Task<(bool success, CompanyDto? data, Dictionary<string, string>? errors)> TryUpsertCompanyAsync(
        int? companyId, UpdateCompanyDto request, int? currentUserId, CancellationToken cancellationToken);

    Task<(bool success, Dictionary<string, string>? errors)> TryDeleteCompanyAsync(int companyId, CancellationToken cancellationToken);
}
