using azureredis;
using StackExchange.Redis;
using System.Text.Json;

public class RedisCacheService : IRedisCacheService
{
    private readonly IDatabase _database;
    private readonly ISubscriber _subscriber;

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
        _subscriber = redis.GetSubscriber();

    }

    public ISubscriber GetSubscriber()
    {
        return _subscriber;
    }

    public async Task<bool> SetAsync<T>(
        string key,
        T value,
        StackExchange.Redis.Expiration expiry)
    {
        var json = JsonSerializer.Serialize(value);

        return await _database.StringSetAsync(
            key,
            json,
            expiry);
    }

    public async Task<bool> SetAsync<T>(
        string key,
        T value)
    {
        var json = JsonSerializer.Serialize(value);

        return await _database.StringSetAsync(
            key,
            json);
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        RedisValue value = await _database.StringGetAsync(key);

        if (!value.HasValue)
            return default;

       // return JsonSerializer.Deserialize<T>(value!);

        return JsonSerializer.Deserialize<T>((string)value);
    }

    public async Task<bool> RemoveAsync(string key)
    {
        return await _database.KeyDeleteAsync(key);
    }

    public async Task<bool> ExistsAsync(string key)
    {
        return await _database.KeyExistsAsync(key);
    }

    public async Task<long> IncrementAsync(string key)
    {
        return await _database.StringIncrementAsync(key);
    }

    public async Task<bool> ExpireAsync(string key, TimeSpan expiry)
    {
        return await _database.KeyExpireAsync(key, expiry);
    }

    public async Task PublishAsync(string channel, string message)
    {
        await _subscriber.PublishAsync(channel, message);
    }
}