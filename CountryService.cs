using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace azureredis
{
    public class CountryService : ICountryService
    {
        private readonly IMemoryCache _memory;
        private readonly RedisCacheService _redis;
        private readonly AppDbContext _db;

        private const string CacheKey = "lookup:countries";

        public CountryService(
            IMemoryCache memory,
            RedisCacheService redis,
            AppDbContext db)
        {
            _memory = memory;
            _redis = redis;
            _db = db;
        }

        public async Task<List<Country>> GetCountries()
        {
            // L1 Cache
            if (_memory.TryGetValue(CacheKey, out List<Country> countries))
                return countries;

            // L2 Cache
            countries = await _redis.GetAsync<List<Country>>(CacheKey);

            if (countries != null)
            {
                _memory.Set(CacheKey, countries,
                    TimeSpan.FromMinutes(10));

                return countries;
            }

            // Database
            countries = await _db.Countries.ToListAsync();

            await _redis.SetAsync(CacheKey,
                countries,
                TimeSpan.FromHours(12));

            _memory.Set(CacheKey,
                countries,
                TimeSpan.FromMinutes(10));

            return countries;
        }

        public async Task UpdateCountry(Country country)
        {
            _db.Update(country);

            await _db.SaveChangesAsync();

            await _redis.RemoveAsync("lookup:countries");

            await _redis.PublishAsync(
                "cache-invalidation",
                "lookup:countries");
        }
    }
}
