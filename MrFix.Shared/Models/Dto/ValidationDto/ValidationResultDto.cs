#region

using System.Collections.Generic;
using System.Linq;

#endregion

namespace MrFix.Shared.Models.Dto.ValidationDto
{
    public class ValidationResultDto
    {
        public ValidationResultDto(Dictionary<string, string> errors)
        {
            Errors = errors?
                .Select(x => new ValidationErrorDto(x.Key, x.Value))
                .ToList() ?? new();
        }

        public ValidationResultDto(string field, string error)
        {
            Errors = new List<ValidationErrorDto>
            {
                new ValidationErrorDto(field, error)
            };
        }

        public List<ValidationErrorDto> Errors { get; }
    }
}
