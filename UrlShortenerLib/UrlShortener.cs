using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace UrlShortenerLib
{
    public class UrlShortener
    {
        private readonly IUrlStore _store;
        private readonly Base62Encoder _encoder = new();
        private readonly string _baseUrl;

        public UrlShortener(IUrlStore store, IOptions<UrlShortenerOptions> optionsAccessor)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));

            var options = optionsAccessor?.Value
                ?? throw new ArgumentNullException(nameof(optionsAccessor), "UrlShortenerOptions must be configured.");

            // Access BaseUrl – this will throw if not set properly (due to setter validation)
            _baseUrl = options.BaseUrl;

            // Extra safety check (should never happen if setter works)
            if (string.IsNullOrWhiteSpace(_baseUrl))
            {
                throw new InvalidOperationException("BaseUrl was not properly configured in UrlShortenerOptions.");
            }
        }

        public async Task<string> ShortenAsync(string originalUrl, DateTime? expires = null)
        {
            if (!Uri.TryCreate(originalUrl, UriKind.Absolute, out _))
            {
                throw new ArgumentException("Invalid absolute URL", nameof(originalUrl));
            }

            long id = await _store.GetNextIdAsync();
            string shortCode = _encoder.Encode(id);
            await _store.StoreAsync(id, originalUrl, expires);
            return $"{_baseUrl}{shortCode}";
        }

        public async Task<string?> ResolveAsync(string shortCode)
        {
            long id;
            try
            {
                id = _encoder.Decode(shortCode);
            }
            catch
            {
                return null;
            }

            return await _store.GetOriginalUrlAsync(id);
        }
    }
}