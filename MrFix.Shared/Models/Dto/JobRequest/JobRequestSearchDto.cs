using MrFix.Shared.Enums;

namespace MrFix.Shared.Models.Dto.JobRequest
{
    public class JobRequestSearchDto
    {
        public int? CategoryId { get; set; }
        public int? DistrictId { get; set; }
        public JobRequestStatus? Status { get; set; }
        public JobUrgency? Urgency { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}
