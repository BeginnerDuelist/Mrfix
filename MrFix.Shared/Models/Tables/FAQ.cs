namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Dto.FAQ;
using MrFix.Shared.Models.Tables.Base;
using MrFix.Shared.Utils.SeedData;

public class FAQ : BaseTable
{
    public int FaqId { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public int DisplayOrder { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public static FAQ[] SeedData()
    {
        return FaqSeedData.DefaultFaqs;
    }

    public FAQ(UpsertFaqDto dto, int? currentUserId)
    {
        Question = dto.Question;
        Answer = dto.Answer;
        DisplayOrder = dto.DisplayOrder;
        CreatedBy = currentUserId;
    }

    public FAQ()
    {
    }
}
