namespace MrFix.Shared.Models.Tables;

using System.ComponentModel.DataAnnotations.Schema;
using MrFix.Shared.Models.Dto.Quotes;
using MrFix.Shared.Models.Tables.Base;

public class QuoteAddress : BaseTable
{
    public int QuoteAddressId { get; set; }
    public int QuoteId { get; set; }

    [ForeignKey(nameof(QuoteId))]
    public Quote Quote { get; set; }

    public int LocalityId { get; set; }

    [ForeignKey(nameof(LocalityId))]
    public Locality Locality { get; set; }

    public string Street { get; set; }
    public string StreetNumber { get; set; }
    public string Building { get; set; }
    public string Entrance { get; set; }
    public string Apartment { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public QuoteAddress(int quoteId, UpsertQuoteAddressDto dto, int? currentUserId)
    {
        QuoteId = quoteId;
        LocalityId = dto.LocalityId;
        Street = dto.Street;
        StreetNumber = dto.StreetNumber;
        Building = dto.Building;
        Entrance = dto.Entrance;
        Apartment = dto.Apartment;
        CreatedBy = currentUserId;
    }

    public QuoteAddress()
    {
    }
}
