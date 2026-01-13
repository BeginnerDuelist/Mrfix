namespace MrFix.Shared.Models.Tables;

using System.Text.Json;
using MrFix.Shared.Models.Dto.Companies;
using MrFix.Shared.Models.Tables.Base;

public class Company : BaseTable
{
    public int CompanyId { get; set; }
    public string Name { get; set; }
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public string Region { get; set; }
    public string Address { get; set; }
    public string Services { get; set; }
    public string ImageUrl { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public Company(UpdateCompanyDto dto, int? currentUserId)
    {
        Name = dto.Name;
        Rating = dto.Rating;
        Reviews = dto.Reviews;
        Region = dto.Region;
        Address = dto.Address;
        Services = dto.Services != null && dto.Services.Count > 0 
            ? JsonSerializer.Serialize(dto.Services) 
            : null;
        ImageUrl = dto.ImageUrl;
        PhoneNumber = dto.PhoneNumber;
        Email = dto.Email;
        CreatedBy = currentUserId;
    }

    public Company()
    {
    }
}
