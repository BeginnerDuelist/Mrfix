namespace MrFix.Shared.Models.Dto.JobRequest;

using MrFix.Shared.Enums;

public class GetJobRequestDto : JobRequestDto
{
    public int JobRequestId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string CategoryNameRo { get; set; } = string.Empty;
    public string CategoryNameRu { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }
    public JobUrgency Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int QuotesCount { get; set; }
    public string DistrictName { get; set; }
    public string LocalityName { get; set; }
    public List<GetJobRequestAttachmentDto> Attachments { get; set; } = new();
}




