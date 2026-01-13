namespace MrFix.Shared.Models.Dto.Quotes;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class QuoteAddressDto
{
    public int QuoteAddressId { get; set; }
    public int QuoteId { get; set; }

    public int LocalityId { get; set; }

    public string LocalityName { get; set; }

    public string DistrictName { get; set; }

    public LocalityType LocalityType { get; set; }

    public string Street { get; set; }

    public string StreetNumber { get; set; }

    public string Building { get; set; }

    public string Entrance { get; set; }

    public string Apartment { get; set; }

    public string LastUpdatedBy { get; set; }
    public DateTime LastUpdateAtUtc { get; set; }

    public QuoteAddressDto(QuoteAddress quoteAddress)
    {
        QuoteAddressId = quoteAddress.QuoteAddressId;
        QuoteId = quoteAddress.QuoteId;
        LocalityId = quoteAddress.LocalityId;
        LocalityName = quoteAddress.Locality?.Name ?? string.Empty;
        DistrictName = quoteAddress.Locality?.District?.Name ?? string.Empty;
        LocalityType = quoteAddress.Locality?.Type ?? LocalityType.Oras;
        Street = quoteAddress.Street;
        StreetNumber = quoteAddress.StreetNumber;
        Building = quoteAddress.Building;
        Entrance = quoteAddress.Entrance;
        Apartment = quoteAddress.Apartment;
        LastUpdatedBy = quoteAddress.UpdatedByUser?.FullName ?? quoteAddress.CreatedByUser?.FullName ?? string.Empty;
        LastUpdateAtUtc = quoteAddress.UpdatedAtUtc ?? quoteAddress.CreatedAtUtc;
    }
}
