using Microsoft.AspNetCore.Http;

namespace MrFix.Shared.Exceptions;

public class BadRequestException : AppException
{
    public override int StatusCode => StatusCodes.Status400BadRequest;

    public BadRequestException(string message) : base(message)
    {
    }

    public BadRequestException(string field, string error) : base(field, error)
    {
    }

    public BadRequestException(Dictionary<string, string[]> errors) 
        : base("One or more validation errors occurred.", errors)
    {
    }
}

