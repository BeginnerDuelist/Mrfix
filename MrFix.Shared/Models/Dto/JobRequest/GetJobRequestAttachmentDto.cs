using MrFix.Shared.Enums;

namespace MrFix.Shared.Models.Dto.JobRequest
{
    public class GetJobRequestAttachmentDto
    {
        public int JobRequestAttachmentId { get; set; }
        public string StorageReference { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string? FileType { get; set; }
    }
}
