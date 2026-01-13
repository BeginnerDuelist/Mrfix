namespace MrFix.Shared.Models.Tables;

public class Favorite
{
    public int FavoriteId { get; set; }
    public int UserId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
}





