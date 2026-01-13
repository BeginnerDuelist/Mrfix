using Microsoft.AspNetCore.Http;

namespace MrFix.Shared.Exceptions;

public class ForbiddenException : AppException
{
    public override int StatusCode => StatusCodes.Status403Forbidden;

    public ForbiddenException(string message = "You do not have permission to perform this action.") 
        : base(message)
    {
    }

    public ForbiddenException(string field, string error) : base(field, error)
    {
    }
}

