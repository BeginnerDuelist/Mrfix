using Microsoft.AspNetCore.Http;

namespace MrFix.Shared.Exceptions;

public class UnauthorizedException : AppException
{
    public override int StatusCode => StatusCodes.Status401Unauthorized;

    public UnauthorizedException(string message = "You are not authorized to access this resource.") 
        : base(message)
    {
    }

    public UnauthorizedException(string field, string error) : base(field, error)
    {
    }
}

