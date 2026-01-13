namespace MrFix.Shared.Models.Dto.Professional;

public class ProfessionalSearchDto
{
    public int? CategoryId { get; set; }
    public int? DistrictId { get; set; }
    public int? LocalityId { get; set; }
    public bool? IsVerified { get; set; }
    public decimal? MinRating { get; set; }
    public string? SortBy { get; set; } // "rating", "reviews", "experience"
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

