namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

/// <summary>
/// Înregistrare plată efectuată în sistem
/// </summary>
public class Payment : BaseTable
{
    public int PaymentId { get; set; }
    
    /// <summary>
    /// Utilizatorul care a efectuat plata
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Abonamentul pentru care s-a făcut plata (dacă este cazul)
    /// </summary>
    public int? SubscriptionId { get; set; }
    
    /// <summary>
    /// Suma plătită
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Moneda (MDL, EUR, USD, etc.)
    /// </summary>
    public string Currency { get; set; } = "MDL";
    
    /// <summary>
    /// Tipul plății (Subscription, OneTime, Commission, TransactionFee)
    /// </summary>
    public PaymentType PaymentType { get; set; }
    
    /// <summary>
    /// Status plată (Pending, Completed, Failed, Refunded)
    /// </summary>
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    /// <summary>
    /// ID tranzacție de la payment gateway
    /// </summary>
    public string? TransactionId { get; set; }
    
    /// <summary>
    /// Payment gateway utilizat (Stripe, PayPal, etc.)
    /// </summary>
    public string? PaymentGateway { get; set; }
    
    /// <summary>
    /// Descriere plată
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Metadata suplimentară în JSON
    /// </summary>
    public string? MetadataJson { get; set; }
    
    /// <summary>
    /// Data completării plății
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// Mesaj de eroare (dacă plata a eșuat)
    /// </summary>
    public string? ErrorMessage { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Subscription? Subscription { get; set; }
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }
}
