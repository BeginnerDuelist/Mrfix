namespace MrFix.Services.Services.CompanyContextService;

using Microsoft.AspNetCore.Http;

public class CompanyContextService : ICompanyContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string SessionKey = "CompanyId";

    public CompanyContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? GetCurrentCompanyId()
    {
        return _httpContextAccessor.HttpContext?.Session.GetInt32(SessionKey);
    }

    public void SetCurrentCompanyId(int? companyId)
    {
        if (_httpContextAccessor.HttpContext?.Session != null)
        {
            if (companyId.HasValue)
            {
                _httpContextAccessor.HttpContext.Session.SetInt32(SessionKey, companyId.Value);
            }
            else
            {
                _httpContextAccessor.HttpContext.Session.Remove(SessionKey);
            }
        }
    }
}
