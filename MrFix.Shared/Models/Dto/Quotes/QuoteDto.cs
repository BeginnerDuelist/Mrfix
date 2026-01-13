namespace MrFix.Shared.Models.Dto.Quotes;

using MrFix.Shared.Models.Tables;

public class QuoteDto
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
    public DateTime CreatedAtUtc { get; set; }

    public QuoteDto(Quote quote)
    {
        QuoteId = quote.QuoteId;
        Region = quote.Region;
        District = quote.District;
        Description = quote.Description;
        Name = quote.Name;
        Phone = quote.Phone;
        Email = quote.Email;
        Location = quote.Location;
        Status = quote.Status;
        CreatedAtUtc = quote.CreatedAtUtc;
    }
}
