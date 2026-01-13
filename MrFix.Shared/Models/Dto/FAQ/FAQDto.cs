using MrFix.Shared.Models.Tables;

namespace MrFix.Shared.Models.Dto.FAQ;

public class FaqDto
{
    public int FaqId { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public int DisplayOrder { get; set; }
    public string LastUpdatedby { get; set; } = string.Empty;
    public DateTime LastUpdateAtUtc { get; set; }

    public FaqDto(Models.Tables.FAQ faq)
    {
        FaqId = faq.FaqId;
        Question = faq.Question;
        Answer = faq.Answer;
        DisplayOrder = faq.DisplayOrder;
        LastUpdatedby = faq.UpdatedByUser?.FullName ?? faq.CreatedByUser?.FullName;
        LastUpdateAtUtc = faq.UpdatedAtUtc ?? faq.CreatedAtUtc;
    }
}
