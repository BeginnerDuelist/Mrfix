namespace MrFix.Shared.Models.Dto.FAQ;

public class UpsertFaqDto
{
    public string Question { get; set; }
    public string Answer { get; set; }
    public int DisplayOrder { get; set; }
}
