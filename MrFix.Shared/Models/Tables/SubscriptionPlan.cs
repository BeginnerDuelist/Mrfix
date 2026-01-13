namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

/// <summary>
/// Definiție plan de abonament (configurabil de admin)
/// </summary>
public class SubscriptionPlan : BaseTable
{
    public int SubscriptionPlanId { get; set; }
    
    /// <summary>
    /// Tipul planului (ClientBasic, ClientPremium, ProfessionalBasic, etc.)
    /// </summary>
    public SubscriptionPlanType PlanType { get; set; }
    
    /// <summary>
    /// Numele planului în română
    /// </summary>
    public string NameRo { get; set; } = string.Empty;
    
    /// <summary>
    /// Numele planului în rusă
    /// </summary>
    public string NameRu { get; set; } = string.Empty;
    
    /// <summary>
    /// Descriere plan în română
    /// </summary>
    public string? DescriptionRo { get; set; }
    
    /// <summary>
    /// Descriere plan în rusă
    /// </summary>
    public string? DescriptionRu { get; set; }
    
    /// <summary>
    /// Preț în MDL per lună
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Preț anual (dacă există discount)
    /// </summary>
    public decimal? YearlyPrice { get; set; }
    
    /// <summary>
    /// Limită job requests per lună (pentru clienți)
    /// </summary>
    public int? JobRequestsLimit { get; set; }
    
    /// <summary>
    /// Limită quotes per lună (pentru profesioniști)
    /// </summary>
    public int? QuotesLimit { get; set; }
    
    /// <summary>
    /// Procent comision pe tranzacții
    /// </summary>
    public decimal CommissionPercentage { get; set; }
    
    /// <summary>
    /// Are acces la profil verificat
    /// </summary>
    public bool HasVerifiedBadge { get; set; }
    
    /// <summary>
    /// Are prioritate în căutări
    /// </summary>
    public bool HasSearchPriority { get; set; }
    
    /// <summary>
    /// Are acces la statistici avansate
    /// </summary>
    public bool HasAdvancedStats { get; set; }
    
    /// <summary>
    /// Are notificări prioritare
    /// </summary>
    public bool HasPriorityNotifications { get; set; }
    
    /// <summary>
    /// Are acces la chat direct
    /// </summary>
    public bool HasDirectChat { get; set; }
    
    /// <summary>
    /// Poate crea cereri/oferte urgente
    /// </summary>
    public bool CanCreateUrgent { get; set; }
    
    /// <summary>
    /// Are asigurare servicii inclusă
    /// </summary>
    public bool HasInsurance { get; set; }
    
    /// <summary>
    /// Are suport prioritar
    /// </summary>
    public bool HasPrioritySupport { get; set; }
    
    /// <summary>
    /// Poate exporta date
    /// </summary>
    public bool CanExportData { get; set; }
    
    /// <summary>
    /// Planul este activ și disponibil pentru achiziție
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Este plan implicit (default pentru utilizatori noi)
    /// </summary>
    public bool IsDefault { get; set; } = false;
    
    /// <summary>
    /// Ordine de afișare
    /// </summary>
    public int SortOrder { get; set; }
    
    /// <summary>
    /// Funcționalități suplimentare în JSON (pentru flexibilitate)
    /// </summary>
    public string? FeaturesJson { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
