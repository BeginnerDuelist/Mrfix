namespace MrFix.Shared.Models.Tables.Base;

public abstract class BaseTable
{
    public int? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
