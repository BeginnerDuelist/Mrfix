namespace MrFix.Shared.Models.Dto.ValidationDto
{
    public class ValidationErrorDto
    {
        public ValidationErrorDto(string field, string errorCode, string? error = null)
        {
            Field = field;
            Error = error;
            ErrorCode = errorCode;
        }

        public string Field { get; }
        public string ErrorCode { get; }
        public string? Error { get; }
    }
}



