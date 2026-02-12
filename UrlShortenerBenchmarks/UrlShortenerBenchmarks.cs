using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using UrlShortenerLib;

namespace UrlShortenerBenchmarks
{
    [MemoryDiagnoser]
    [WarmupCount(3)]
    [IterationCount(5)]
    public class UrlShortenerBenchmarks
    {
        private UrlShortener _shortener = null!;
        private string _shortCode = null!;
        private const string LongUrl = "https://example.com/very/long/url/with/parameters?query=123&test=abc";

        [GlobalSetup]
        public async Task GlobalSetup()
        {
            var store = new MemoryUrlStore();  // isolated & fast for benchmarks

            var options = new UrlShortenerOptions
            {
                BaseUrl = "https://s.example/"   // ? placeholder – no real localhost
                // If testing with Redis: RedisConnectionString = "localhost"
            };

            var optionsWrapper = new OptionsWrapper<UrlShortenerOptions>(options);

            _shortener = new UrlShortener(store, optionsWrapper);

            var shortUrl = await _shortener.ShortenAsync(LongUrl);
            _shortCode = shortUrl.Replace("https://s.example/", "");
        }

        [Benchmark(Baseline = true)]
        public async Task<string> Shorten()
        {
            return await _shortener.ShortenAsync(LongUrl);
        }

        [Benchmark]
        public async Task<string?> Resolve()
        {
            return await _shortener.ResolveAsync(_shortCode);
        }
    }
}