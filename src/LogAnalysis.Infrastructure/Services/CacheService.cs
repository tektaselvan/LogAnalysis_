using System.Collections.Concurrent;
using System.Text.Json;
using LogAnalysis.Application.Common.Interfaces;
using StackExchange.Redis;

namespace LogAnalysis.Infrastructure.Services;

public class CacheService : ICacheService
{
    private readonly IDatabase? _redisDb;
    private readonly ConcurrentDictionary<string, (string Value, DateTime Expiry)> _memoryCache = new();

    public CacheService(IConnectionMultiplexer? redis = null)
    {
        _redisDb = redis?.GetDatabase();
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        if (_redisDb != null)
        {
            var value = await _redisDb.StringGetAsync(key);
            return value.IsNull ? default : JsonSerializer.Deserialize<T>(value!);
        }

        if (_memoryCache.TryGetValue(key, out var cached) && cached.Expiry > DateTime.UtcNow)
            return JsonSerializer.Deserialize<T>(cached.Value);

        return default;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(value);
        var exp = expiry ?? TimeSpan.FromMinutes(10);

        if (_redisDb != null)
        {
            await _redisDb.StringSetAsync(key, json, exp);
            return;
        }

        _memoryCache[key] = (json, DateTime.UtcNow.Add(exp));
        await Task.CompletedTask;
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        if (_redisDb != null) { await _redisDb.KeyDeleteAsync(key); return; }
        _memoryCache.TryRemove(key, out _);
        await Task.CompletedTask;
    }
}
