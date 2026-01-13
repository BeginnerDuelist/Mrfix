namespace MrFix.Shared.Models.Dto.Companies;

using System.Text.Json;
using MrFix.Shared.Models.Tables;

public class CompanyDto
{
    public int CompanyId { get; set; }
    public string Name { get; set; }
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public string Region { get; set; }
    public string Address { get; set; }
    public List<string> Services { get; set; }
    public string ImageUrl { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }

    public CompanyDto(Company company)
    {
        CompanyId = company.CompanyId;
        Name = company.Name;
        Rating = company.Rating;
        Reviews = company.Reviews;
        Region = company.Region;
        Address = company.Address;
        Services = !string.IsNullOrWhiteSpace(company.Services)
            ? JsonSerializer.Deserialize<List<string>>(company.Services) ?? new List<string>()
            : new List<string>();
        ImageUrl = company.ImageUrl;
        PhoneNumber = company.PhoneNumber;
        Email = company.Email;
    }
}
