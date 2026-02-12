using StackExchange.Redis;
using System;
using System.Threading.Tasks;

namespace UrlShortenerLib
{
    public class RedisUrlStore : IUrlStore
    {
        private readonly ConnectionMultiplexer _redis;
        private readonly IDatabase _db;

        public RedisUrlStore(string connectionString = "localhost")
        {
            _redis = ConnectionMultiplexer.Connect(connectionString);
            _db = _redis.GetDatabase();
        }

        public async Task<long> GetNextIdAsync()
        {
            return await _db.StringIncrementAsync("url:counter",100000);
        }

        public async Task StoreAsync(long id, string originalUrl, DateTime? expires = null)
        {
            await _db.StringSetAsync($"url:{id}", originalUrl);
            if (expires.HasValue)
            {
                await _db.KeyExpireAsync($"url:{id}", expires.Value - DateTime.UtcNow);
            }
        }

        public async Task<string?> GetOriginalUrlAsync(long id)
        {
            return await _db.StringGetAsync($"url:{id}");
        }
    }
}