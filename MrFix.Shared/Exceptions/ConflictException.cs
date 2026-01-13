using Microsoft.AspNetCore.Http;

namespace MrFix.Shared.Exceptions;

public class ConflictException : AppException
{
    public override int StatusCode => StatusCodes.Status409Conflict;

    public ConflictException(string message) : base(message)
    {
    }

    public ConflictException(string field, string error) : base(field, error)
    {
    }

    public ConflictException(string entityName, string field, object value) 
        : base(field, $"{entityName} with {field} '{value}' already exists.")
    {
    }
}

