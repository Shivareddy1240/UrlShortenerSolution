using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace UrlShortenerLib
{
    public class MemoryUrlStore : IUrlStore
    {
        private readonly ConcurrentDictionary<long, (string Url, DateTime? Expires)> _store = new();
        private long _counter = 0;

        public Task<long> GetNextIdAsync()
        {
            return Task.FromResult(Interlocked.Increment(ref _counter));
        }

        public Task StoreAsync(long id, string originalUrl, DateTime? expires = null)
        {
            _store[id] = (originalUrl, expires);
            return Task.CompletedTask;
        }

        public Task<string?> GetOriginalUrlAsync(long id)
        {
            if (_store.TryGetValue(id, out var value))
            {
                if (value.Expires.HasValue && value.Expires.Value < DateTime.UtcNow)
                {
                    _store.TryRemove(id, out _);
                    return Task.FromResult<string?>(null);
                }
                return Task.FromResult<string?>(value.Url);
            }
            return Task.FromResult<string?>(null);
        }
    }
}