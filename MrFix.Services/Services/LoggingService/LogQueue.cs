namespace MrFix.Services.Services.LoggingService;

using System.Threading.Channels;

public class LogQueue
{
    private readonly Channel<LogEntry> _queue;

    public LogQueue()
    {
        BoundedChannelOptions options = new BoundedChannelOptions(10000)
        {
            FullMode = BoundedChannelFullMode.Wait
        };
        
        _queue = Channel.CreateBounded<LogEntry>(options);
    }

    public async Task EnqueueAsync(LogEntry logEntry)
    {
        await _queue.Writer.WriteAsync(logEntry);
    }

    public IAsyncEnumerable<LogEntry> DequeueAllAsync(CancellationToken cancellationToken)
    {
        return _queue.Reader.ReadAllAsync(cancellationToken);
    }
}
