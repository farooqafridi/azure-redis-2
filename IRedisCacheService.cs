using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace azureredis
{
    public interface IRedisCacheService
    {

        
        ISubscriber GetSubscriber();
        Task<bool> SetAsync<T>(
            string key,
            T value,
            StackExchange.Redis.Expiration expiry);

        Task<bool> SetAsync<T>(
           string key,
           T value);

        Task<T?> GetAsync<T>(string key);

        Task<bool> RemoveAsync(string key);

        Task<bool> ExistsAsync(string key);

        Task<long> IncrementAsync(string key);

        Task<bool> ExpireAsync(string key, TimeSpan expiry);
    }
}
