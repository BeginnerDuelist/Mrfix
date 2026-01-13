namespace MrFix.Shared.Models.Dto.Quote;

public class GetQuoteResponseDto
{
    public int QuoteResponseId { get; set; }
    public int JobRequestId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public int ProfessionalProfileId { get; set; }
    public string ProfessionalName { get; set; } = string.Empty;
    public string? ProfessionalAvatarUrl { get; set; }
    public bool ProfessionalIsVerified { get; set; }
    public decimal ProfessionalRating { get; set; }
    public int ProfessionalReviews { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "MDL";
    public string? Description { get; set; }
    public string? EstimatedDuration { get; set; }
    public bool IncludedMaterials { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? ValidUntil { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

