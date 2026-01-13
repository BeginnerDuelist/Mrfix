namespace MrFix.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Companies;
using MrFix.Services.Services.CompanyService;
using MrFix.Services.Services.UserContextService;

[ApiController]
[Route("api/[controller]")]
public class CompanyController(ICompanyService companyService, IUserContextService userContextService) : BaseController
{
    private readonly ICompanyService _companyService = companyService;
    private readonly IUserContextService _userContextService = userContextService;

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<CompanyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCompanies([FromQuery] string? region, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _companyService.GetAllCompaniesAsync(region, cancellationToken));
    }

    [HttpGet("{companyId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CompanyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCompanyById(int companyId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _companyService.GetCompanyByIdAsync(companyId, cancellationToken));
    }

    [HttpPost]
    [HttpPut("{companyId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CompanyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpsertCompany(int? companyId, [FromBody] UpdateCompanyDto request, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _companyService.TryUpsertCompanyAsync(companyId, request, await _userContextService.GetCurrentUserIdAsync(), cancellationToken));
    }

    [HttpDelete("{companyId:int}")]
    [Authorize(RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteCompany(int companyId, CancellationToken cancellationToken)
    {
        return DynamicResultResponse(await _companyService.TryDeleteCompanyAsync(companyId, cancellationToken));
    }
}
