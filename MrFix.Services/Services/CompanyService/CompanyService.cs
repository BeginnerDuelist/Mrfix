namespace MrFix.Services.Services.CompanyService;

using System.Collections.Generic;
using MrFix.Shared.Constants;
using MrFix.Shared.Models.Dto.Companies;
using MrFix.Repositories_.Repositories.CompanyRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using Microsoft.Extensions.Logging;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CompanyService> _logger;

    public CompanyService(ICompanyRepository companyRepository, IUnitOfWork unitOfWork, ILogger<CompanyService> logger)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<List<CompanyDto>> GetAllCompaniesAsync(string? region, CancellationToken cancellationToken)
    {
        return (await _companyRepository.GetAllCompaniesAsync(region, cancellationToken))
            .Select(x => new CompanyDto(x))
            .ToList();
    }

    public async Task<CompanyDto?> GetCompanyByIdAsync(int companyId, CancellationToken cancellationToken)
    {
        var company = await _companyRepository.GetCompanyByIdAsync(companyId, cancellationToken);
        return company != null ? new CompanyDto(company) : null;
    }

    public async Task<(bool success, CompanyDto? data, Dictionary<string, string>? errors)> TryUpsertCompanyAsync(
        int? companyId, UpdateCompanyDto request, int? currentUserId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var result = companyId != null
                ? await _companyRepository.UpdateCompanyAsync(companyId.Value, request, currentUserId, cancellationToken)
                : await _companyRepository.AddCompanyAsync(request, currentUserId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            if (result == null)
            {
                errors.Add(nameof(result), ErrorCodes.Common.NotFound);
                return (false, null, errors);
            }

            return (true, new CompanyDto(result), null);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error upserting company {CompanyId}", companyId);
            errors.Add(nameof(request.Name), ErrorCodes.Company.SaveFailed);
            return (false, null, errors);
        }
    }

    public async Task<(bool success, Dictionary<string, string>? errors)> TryDeleteCompanyAsync(int companyId, CancellationToken cancellationToken)
    {
        Dictionary<string, string> errors = new();
        try
        {
            if (!await _companyRepository.DeleteCompanyAsync(companyId, cancellationToken))
            {
                errors.Add(nameof(companyId), ErrorCodes.Company.DeleteFailed);
                return (false, errors);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting company {CompanyId}", companyId);
            errors.Add(nameof(companyId), ErrorCodes.Company.DeleteFailed);
            return (false, errors);
        }
    }
}
