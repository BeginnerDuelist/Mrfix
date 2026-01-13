namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Dto.Quotes;

using MrFix.Shared.Models.Tables.Base;

public class Quote : BaseTable
{
    public int QuoteId { get; set; }
    public string Region { get; set; }
    public string District { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Location { get; set; }
    public string Status { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public Quote(CreateQuoteDto dto, string status, int? currentUserId)
    {
        Region = dto.Region;
        District = dto.District;
        Description = dto.Description;
        Name = dto.Name;
        Phone = dto.Phone;
        Email = dto.Email;
        Location = dto.Location;
        Status = status;
        CreatedBy = currentUserId;
    }

    public Quote()
    {
    }
}
