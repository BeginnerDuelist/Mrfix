namespace MrFix.Shared.Models.Dto.Companies;

public class UpdateCompanyDto
{
    public string Name { get; set; }
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public string Region { get; set; }
    public string Address { get; set; }
    public List<string> Services { get; set; }
    public string ImageUrl { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}
