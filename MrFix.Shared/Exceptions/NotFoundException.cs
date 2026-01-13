using Microsoft.AspNetCore.Http;

namespace MrFix.Shared.Exceptions;

public class NotFoundException : AppException
{
    public override int StatusCode => StatusCodes.Status404NotFound;

    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string entityName, object id) 
        : base($"{entityName} with id '{id}' was not found.")
    {
    }

    public NotFoundException(string field, string error) : base(field, error)
    {
    }
}

