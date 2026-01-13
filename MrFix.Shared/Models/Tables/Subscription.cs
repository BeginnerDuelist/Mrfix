namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

/// <summary>
/// Abonament activ al unui utilizator la un plan
/// </summary>
public class Subscription : BaseTable
{
    public int SubscriptionId { get; set; }
    
    /// <summary>
    /// Utilizatorul care deține abonamentul
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Planul de abonament ales
    /// </summary>
    public int SubscriptionPlanId { get; set; }
    
    /// <summary>
    /// Status abonament (Active, Expired, Cancelled, Suspended)
    /// </summary>
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    
    /// <summary>
    /// Data de început a abonamentului
    /// </summary>
    public DateTime StartDate { get; set; }
    
    /// <summary>
    /// Data de expirare a abonamentului
    /// </summary>
    public DateTime? EndDate { get; set; }
    
    /// <summary>
    /// Abonamentul se reînnoiește automat
    /// </summary>
    public bool AutoRenew { get; set; } = true;
    
    /// <summary>
    /// Următoarea dată de plată
    /// </summary>
    public DateTime? NextBillingDate { get; set; }
    
    /// <summary>
    /// Prețul plătit pentru acest abonament (poate diferi de planul curent dacă există promoții)
    /// </summary>
    public decimal PricePaid { get; set; }
    
    /// <summary>
    /// Data anulării (dacă este cazul)
    /// </summary>
    public DateTime? CancelledAt { get; set; }
    
    /// <summary>
    /// Motivul anulării
    /// </summary>
    public string? CancellationReason { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }
}
