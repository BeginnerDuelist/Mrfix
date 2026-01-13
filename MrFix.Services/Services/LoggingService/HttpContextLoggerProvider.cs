namespace MrFix.Services.Services.LoggingService;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

public class HttpContextLoggerProvider : ILoggerProvider
{
    private readonly LogQueue _logQueue;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;

    public HttpContextLoggerProvider(
        LogQueue logQueue,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
    {
        _logQueue = logQueue;
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new HttpContextLogger(_logQueue, categoryName, _httpContextAccessor, _configuration);
    }

    public void Dispose()
    {
    }
}
