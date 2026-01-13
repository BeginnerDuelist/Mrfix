namespace MrFix.Shared.Exceptions;

public abstract class AppException : Exception
{
    public Dictionary<string, string[]> Errors { get; }
    public abstract int StatusCode { get; }

    protected AppException(string message) : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    protected AppException(string message, Dictionary<string, string[]> errors) : base(message)
    {
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    protected AppException(string field, string error) : base(error)
    {
        Errors = new Dictionary<string, string[]>
        {
            { field, new[] { error } }
        };
    }
}

