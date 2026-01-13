namespace MrFix.Shared.Models.Dto.Quote;

public class CreateQuoteResponseDto
{
    public int JobRequestId { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? EstimatedDuration { get; set; }
    public bool IncludedMaterials { get; set; } = false;
    public DateTime? ValidUntil { get; set; }
}

