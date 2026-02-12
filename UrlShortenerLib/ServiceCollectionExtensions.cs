using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace UrlShortenerLib
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds UrlShortener and required services using a configuration callback.
        /// </summary>
        public static IServiceCollection AddUrlShortener(
            this IServiceCollection services,
            Action<UrlShortenerOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);

            services.Configure(configure);

            // Validate options early when resolved
            services.AddSingleton<IValidateOptions<UrlShortenerOptions>, UrlShortenerOptionsValidator>();

            services.AddSingleton<IUrlStore>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<UrlShortenerOptions>>().Value;
                return new RedisUrlStore(options.RedisConnectionString);
            });

            services.AddSingleton<UrlShortener>();

            return services;
        }

        /// <summary>
        /// Adds UrlShortener with explicit base URL (convenience overload).
        /// </summary>
        public static IServiceCollection AddUrlShortener(
            this IServiceCollection services,
            string baseUrl,
            string? redisConnection = null)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("baseUrl is required", nameof(baseUrl));

            return services.AddUrlShortener(options =>
            {
                options.BaseUrl = baseUrl;
                if (redisConnection is not null)
                    options.RedisConnectionString = redisConnection;
            });
        }
    }

    // Optional: early validation when options are resolved
    internal class UrlShortenerOptionsValidator : IValidateOptions<UrlShortenerOptions>
    {
        public ValidateOptionsResult Validate(string? name, UrlShortenerOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.BaseUrl))
            {
                return ValidateOptionsResult.Fail("BaseUrl is required.");
            }

            return ValidateOptionsResult.Success;
        }
    }
}