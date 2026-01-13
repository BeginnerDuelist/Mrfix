namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Tables.Base;

public class ProfessionalProfile : BaseTable
{
    public int ProfessionalProfileId { get; set; }
    public int UserId { get; set; }
    public string? Bio { get; set; }
    public int? ExperienceYears { get; set; }
    public decimal? HourlyRate { get; set; }
    public bool IsVerified { get; set; } = false;
    public DateTime? VerifiedAt { get; set; }
    public int? VerifiedBy { get; set; }
    public int TotalJobsCompleted { get; set; } = 0;
    public decimal AverageRating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;
    public string? ResponseTime { get; set; } // "în câteva ore", "în aceeași zi"

    // Navigation properties
    public User User { get; set; } = null!;
    public User? VerifiedByUser { get; set; }
    public ICollection<ProfessionalService> ProfessionalServices { get; set; } = new List<ProfessionalService>();
    public ICollection<ServiceArea> ServiceAreas { get; set; } = new List<ServiceArea>();
    public ICollection<VerificationDocument> VerificationDocuments { get; set; } = new List<VerificationDocument>();
    public ICollection<QuoteResponse> QuoteResponses { get; set; } = new List<QuoteResponse>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}





