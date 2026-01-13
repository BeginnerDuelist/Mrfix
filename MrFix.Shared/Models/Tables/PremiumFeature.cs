namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

/// <summary>
/// Funcționalitate premium activă pentru un utilizator (pay-per-use)
/// </summary>
public class PremiumFeature : BaseTable
{
    public int PremiumFeatureId { get; set; }
    
    /// <summary>
    /// Utilizatorul care deține funcționalitatea
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Tipul funcționalității premium
    /// </summary>
    public PremiumFeatureType FeatureType { get; set; }
    
    /// <summary>
    /// Plata asociată cu această funcționalitate
    /// </summary>
    public int? PaymentId { get; set; }
    
    /// <summary>
    /// Data activării funcționalității
    /// </summary>
    public DateTime ActivatedAt { get; set; }
    
    /// <summary>
    /// Data expirării funcționalității (dacă este limitată în timp)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
    
    /// <summary>
    /// Funcționalitatea este încă activă
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// ID entitate asociată (de ex. JobRequestId pentru UrgentRequest)
    /// </summary>
    public int? RelatedEntityId { get; set; }
    
    /// <summary>
    /// Tip entitate asociată (JobRequest, Quote, etc.)
    /// </summary>
    public string? RelatedEntityType { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Payment? Payment { get; set; }
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }
}
