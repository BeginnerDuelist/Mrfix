namespace MrFix.Repositories_.Repositories.CompanyRepository;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MrFix.Repositories_.Data;
using MrFix.Repositories_.Repositories;
using MrFix.Shared.Models.Dto.Companies;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Services;

public class CompanyRepository(ApplicationDbContext dbContext, ICacheService cache) : BaseRepository(cache), ICompanyRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private const string CompaniesCacheKey = "Companies_All";

    private async Task<List<Company>> _retrieveCompaniesAsync(string? region, CancellationToken cancellationToken)
    {
        IQueryable<Company> query = _dbContext.Companies
            .AsNoTracking()
            .Include(c => c.UpdatedByUser)
            .Include(c => c.CreatedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(region))
        {
            query = query.Where(c => c.Region == region);
        }

        return await query
            .OrderByDescending(c => c.Rating)
            .ThenByDescending(c => c.Reviews)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Company>> GetAllCompaniesAsync(string? region, CancellationToken cancellationToken)
    {
        string cacheKey = string.IsNullOrWhiteSpace(region) 
            ? CompaniesCacheKey 
            : $"{CompaniesCacheKey}_Region_{region}";
        
        return GetCachedOrAddAsync(cacheKey, () => _retrieveCompaniesAsync(region, cancellationToken));
    }

    public async Task<Company?> GetCompanyByIdAsync(int companyId, CancellationToken cancellationToken)
    {
        // Try to get from all cached companies first
        List<Company> allCompanies = await GetAllCompaniesAsync(null, cancellationToken);
        Company? company = allCompanies.FirstOrDefault(c => c.CompanyId == companyId);
        
        if (company != null)
        {
            return company;
        }

        // If not found in cache, query directly (might be filtered by region)
        return await _dbContext.Companies
            .AsNoTracking()
            .Include(c => c.UpdatedByUser)
            .Include(c => c.CreatedByUser)
            .FirstOrDefaultAsync(c => c.CompanyId == companyId, cancellationToken);
    }

    private async Task<Company> _addCompanyInternalAsync(UpdateCompanyDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        EntityEntry<Company> companyEntry = await _dbContext.Companies.AddAsync(new Company(dto, currentUserId), cancellationToken);
        return companyEntry.Entity;
    }

    private async Task<Company?> _updateCompanyInternalAsync(int companyId, UpdateCompanyDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        string? servicesJson = dto.Services != null && dto.Services.Count > 0 
            ? JsonSerializer.Serialize(dto.Services) 
            : null;

        int rowsAffected = await _dbContext.Companies
            .Where(c => c.CompanyId == companyId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.Name, dto.Name)
                .SetProperty(c => c.Rating, dto.Rating)
                .SetProperty(c => c.Reviews, dto.Reviews)
                .SetProperty(c => c.Region, dto.Region)
                .SetProperty(c => c.Address, dto.Address)
                .SetProperty(c => c.Services, servicesJson)
                .SetProperty(c => c.ImageUrl, dto.ImageUrl)
                .SetProperty(c => c.PhoneNumber, dto.PhoneNumber)
                .SetProperty(c => c.Email, dto.Email)
                .SetProperty(c => c.UpdatedBy, currentUserId)
                .SetProperty(c => c.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (rowsAffected == 0)
        {
            return null;
        }

        return await GetCompanyByIdAsync(companyId, cancellationToken);
    }

    private async Task<bool> _deleteCompanyInternalAsync(int companyId, CancellationToken cancellationToken)
    {
        int rowsAffected = await _dbContext.Companies
            .Where(c => c.CompanyId == companyId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<Company> AddCompanyAsync(UpdateCompanyDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        return await TryUpdateAndClearCacheAsync(
            () => _addCompanyInternalAsync(dto, currentUserId, cancellationToken),
            CompaniesCacheKey);
    }

    public async Task<Company?> UpdateCompanyAsync(int companyId, UpdateCompanyDto dto, int? currentUserId, CancellationToken cancellationToken)
    {
        Company? result = await _updateCompanyInternalAsync(companyId, dto, currentUserId, cancellationToken);
        if (result != null)
        {
            await _cache.RemoveAsync(CompaniesCacheKey);
        }
        return result;
    }

    public Task<bool> DeleteCompanyAsync(int companyId, CancellationToken cancellationToken)
    {
        return TryDeleteAndClearCacheAsync(
            () => _deleteCompanyInternalAsync(companyId, cancellationToken),
            CompaniesCacheKey);
    }
}
