namespace MrFix.Shared.Models.Dto.Review;

using MrFix.Shared.Enums;

public class ReviewSearchDto
{
    public int? ProfessionalProfileId { get; set; }
    public int? MinRating { get; set; }
    public ReviewStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}


