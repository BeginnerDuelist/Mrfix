namespace MrFix.Shared.Models.Dto.Favorite;

public class GetFavoriteDto
{
    public int FavoriteId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public string ProfessionalName { get; set; } = string.Empty;
    public string? ProfessionalAvatarUrl { get; set; }
    public bool IsVerified { get; set; }
    public decimal Rating { get; set; }
    public int TotalReviews { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}





