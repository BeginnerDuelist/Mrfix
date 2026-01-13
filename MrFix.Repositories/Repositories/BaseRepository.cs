namespace MrFix.Repositories_.Repositories;

using MrFix.Shared.Services;

public abstract class BaseRepository
{
    protected readonly ICacheService _cache;

    protected BaseRepository(ICacheService cache)
    {
        _cache = cache;
    }

    /// <summary>
    /// Gets a value from cache or adds it using the factory function if not found.
    /// </summary>
    protected async Task<T> GetCachedOrAddAsync<T>(string cacheKey, Func<Task<T>> getFn)
    {
        T? value = await _cache.GetAsync<T>(cacheKey);
        if (value == null)
        {
            Console.WriteLine("\nCACHE HASN'T ANY DATA CALLING THE DB");
            value = await getFn();
            await _cache.SetAsync(cacheKey, value);
        }

        Console.WriteLine("RETURNING DATA FROM CACHE");
        return value;
    }

    /// <summary>
    /// Updates an entity and clears the cache if the update is successful.
    /// </summary>
    protected async Task<T> TryUpdateAndClearCacheAsync<T>(Func<Task<T>> updateFn, string cacheKey)
    {
        T updated = await updateFn();
        Console.WriteLine("\nGETTING DATA CALLING THE DB");
        if (updated != null)
        {
            await _cache.RemoveAsync(cacheKey);
            Console.WriteLine("\nREMOVE CACHE");
        }

        return updated;
    }

    /// <summary>
    /// Deletes an entity and clears the cache if the delete is successful.
    /// </summary>
    protected async Task<bool> TryDeleteAndClearCacheAsync(Func<Task<bool>> deleteFn, string cacheKey)
    {
        bool success = await deleteFn();
        Console.WriteLine("\nDELETING");
        if (success)
        {
            await _cache.RemoveAsync(cacheKey);
            Console.WriteLine("\nREMOVE CACHE");
        }

        return success;
    }
}

