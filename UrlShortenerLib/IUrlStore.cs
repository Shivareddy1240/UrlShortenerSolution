using System;
using System.Threading.Tasks;

namespace UrlShortenerLib
{
    public interface IUrlStore
    {
        Task<long> GetNextIdAsync();
        Task StoreAsync(long id, string originalUrl, DateTime? expires = null);
        Task<string?> GetOriginalUrlAsync(long id);
    }
}