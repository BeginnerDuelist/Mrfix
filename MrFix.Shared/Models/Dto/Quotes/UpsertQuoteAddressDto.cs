namespace MrFix.Shared.Models.Dto.Quotes;

public class UpsertQuoteAddressDto
{
    public int LocalityId { get; set; }
    public string Street { get; set; }
    public string StreetNumber { get; set; }
    public string Building { get; set; }
    public string Entrance { get; set; }
    public string Apartment { get; set; }
}
