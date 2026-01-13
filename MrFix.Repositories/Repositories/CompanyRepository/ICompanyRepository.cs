namespace MrFix.Repositories_.Repositories.CompanyRepository;

using MrFix.Shared.Models.Dto.Companies;
using MrFix.Shared.Models.Tables;

public interface ICompanyRepository
{
    Task<List<Company>> GetAllCompaniesAsync(string? region, CancellationToken cancellationToken);

    Task<Company?> GetCompanyByIdAsync(int companyId, CancellationToken cancellationToken);

    Task<Company> AddCompanyAsync(UpdateCompanyDto dto, int? currentUserId, CancellationToken cancellationToken);
    Task<Company?> UpdateCompanyAsync(int companyId, UpdateCompanyDto dto, int? currentUserId, CancellationToken cancellationToken);

    Task<bool> DeleteCompanyAsync(int companyId, CancellationToken cancellationToken);
}
