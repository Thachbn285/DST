using StackExchange.Redis;

namespace DoEcommerce.API.Services;

public interface IRedisService
{
    Task<T?> GetAsync<T>(string key);
    Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry = null);
    Task<bool> DeleteAsync(string key);
    Task<bool> ExistsAsync(string key);
    Task<bool> ExpireAsync(string key, TimeSpan expiry);
    Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null);
    Task<long> IncrementAsync(string key, int value = 1);
    Task<bool> AddToListAsync<T>(string key, T value);
    Task<List<T>> GetListAsync<T>(string key);
    Task<bool> RemoveFromListAsync<T>(string key, T value);
}

public class RedisService : IRedisService
{
    private readonly IDatabase _database;
    private readonly ILogger<RedisService> _logger;

    public RedisService(IConnectionMultiplexer redis, ILogger<RedisService> logger)
    {
        _database = redis.GetDatabase();
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            var value = await _database.StringGetAsync(key);
            if (!value.HasValue)
                return default;

            return JsonSerializer.Deserialize<T>(value!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting value from Redis for key: {Key}", key);
            return default;
        }
    }

    public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        try
        {
            var serialized = JsonSerializer.Serialize(value);
            return await _database.StringSetAsync(key, serialized, expiry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting value in Redis for key: {Key}", key);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(string key)
    {
        try
        {
            return await _database.KeyDeleteAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting key from Redis: {Key}", key);
            return false;
        }
    }

    public async Task<bool> ExistsAsync(string key)
    {
        try
        {
            return await _database.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking key existence in Redis: {Key}", key);
            return false;
        }
    }

    public async Task<bool> ExpireAsync(string key, TimeSpan expiry)
    {
        try
        {
            return await _database.KeyExpireAsync(key, expiry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting expiry for Redis key: {Key}", key);
            return false;
        }
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null)
    {
        var cached = await GetAsync<T>(key);
        if (cached != null)
        {
            return cached;
        }

        var value = await factory();
        await SetAsync(key, value, expiry);
        return value;
    }

    public async Task<long> IncrementAsync(string key, int value = 1)
    {
        try
        {
            return await _database.StringIncrementAsync(key, value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error incrementing Redis key: {Key}", key);
            return 0;
        }
    }

    public async Task<bool> AddToListAsync<T>(string key, T value)
    {
        try
        {
            var serialized = JsonSerializer.Serialize(value);
            return await _database.ListRightPushAsync(key, serialized) > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding to Redis list: {Key}", key);
            return false;
        }
    }

    public async Task<List<T>> GetListAsync<T>(string key)
    {
        try
        {
            var values = await _database.ListRangeAsync(key);
            var result = new List<T>();
            
            foreach (var value in values)
            {
                if (value.HasValue)
                {
                    var deserialized = JsonSerializer.Deserialize<T>(value!);
                    if (deserialized != null)
                        result.Add(deserialized);
                }
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Redis list: {Key}", key);
            return new List<T>();
        }
    }

    public async Task<bool> RemoveFromListAsync<T>(string key, T value)
    {
        try
        {
            var serialized = JsonSerializer.Serialize(value);
            return await _database.ListRemoveAsync(key, serialized) > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing from Redis list: {Key}", key);
            return false;
        }
    }
}
