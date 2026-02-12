using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UrlShortenerLib;

class Program
{
    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices(services =>
            {
                // IMPORTANT: Replace with YOUR real domain / path
                // Do NOT use localhost in production or when sharing the package
                services.AddUrlShortener(
                    baseUrl: "https://short.example.com/",   // ← Change this!
                    redisConnection: "localhost"             // keep for local dev
                );
            })
            .Build();

        var shortener = host.Services.GetRequiredService<UrlShortener>();

        string longUrl = "https://example.com/very/long/path/with/parameters";
        string shortUrl = await shortener.ShortenAsync(longUrl, DateTime.UtcNow.AddDays(1));

        Console.WriteLine($"Shortened URL: {shortUrl}");
        // Example output: https://short.example.com/abc123

        string shortCode = shortUrl.Replace("https://short.example.com/", "");
        string? resolved = await shortener.ResolveAsync(shortCode);
        Console.WriteLine($"Resolved back to: {resolved}");
    }
}