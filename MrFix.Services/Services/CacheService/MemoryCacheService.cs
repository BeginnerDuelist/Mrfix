namespace MrFix.Services.Services.CacheService;

using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MrFix.Shared.Services;
using MrFix.Shared.Settings;

public class MemoryCacheService(IMemoryCache cache, IOptions<CacheSettings> settings) : ICacheService
{
    private readonly ConcurrentDictionary<string, byte> _keys = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(cache.TryGetValue(key, out T? value) ? value : default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        MemoryCacheEntryOptions cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(settings.Value.DefaultExpirationMinutes)
        };

        cacheEntryOptions.RegisterPostEvictionCallback((evictedKey, _, _, _) => _keys.TryRemove(evictedKey.ToString()!, out _));

        cache.Set(key, value, cacheEntryOptions);
        _keys.TryAdd(key, 0);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        cache.Remove(key);
        _keys.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _lock.WaitAsync(cancellationToken);
        try
        {
            List<string> keysToRemove = _keys.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (string key in keysToRemove)
            {
                cache.Remove(key);
                _keys.TryRemove(key, out _);
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (cache.TryGetValue(key, out T? cachedValue) && cachedValue is not null)
        {
            return cachedValue;
        }

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (cache.TryGetValue(key, out cachedValue) && cachedValue is not null)
            {
                return cachedValue;
            }

            T value = await factory();
            await SetAsync(key, value, expiration, cancellationToken);
            return value;
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(cache.TryGetValue(key, out object? _));
    }
}

