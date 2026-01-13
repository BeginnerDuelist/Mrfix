namespace MrFix.Services.Services.CompanyContextService;

public interface ICompanyContextService
{
    int? GetCurrentCompanyId();
    void SetCurrentCompanyId(int? companyId);
}
