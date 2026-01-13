namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

/// <summary>
/// Limite de utilizare pentru un utilizator (resetate lunar)
/// </summary>
public class UsageLimit : BaseTable
{
    public int UsageLimitId { get; set; }
    
    /// <summary>
    /// Utilizatorul căruia îi aparține limita
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Tipul limitei (JobRequestsPerMonth, QuotesPerMonth, etc.)
    /// </summary>
    public UsageLimitType LimitType { get; set; }
    
    /// <summary>
    /// Utilizarea curentă (număr de acțiuni efectuate)
    /// </summary>
    public int CurrentUsage { get; set; } = 0;
    
    /// <summary>
    /// Valoarea maximă a limitei
    /// </summary>
    public int LimitValue { get; set; }
    
    /// <summary>
    /// Data la care limita se resetează
    /// </summary>
    public DateTime ResetDate { get; set; }
    
    /// <summary>
    /// Perioada de resetare în zile (de obicei 30 pentru lunar)
    /// </summary>
    public int ResetPeriodDays { get; set; } = 30;

    // Navigation properties
    public User User { get; set; } = null!;
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }
}
