namespace MrFix.Shared.Models.Dto.Review;

using Microsoft.AspNetCore.Http;

public class CreateReviewDto
{
    public int ProfessionalProfileId { get; set; }
    public int? JobRequestId { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public List<IFormFile>? Attachments { get; set; }
}


