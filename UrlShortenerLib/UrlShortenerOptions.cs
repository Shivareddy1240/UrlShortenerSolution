namespace UrlShortenerLib
{
    /// <summary>
    /// Configuration options for the URL shortener service.
    /// </summary>
    public class UrlShortenerOptions
    {
        private string _baseUrl = string.Empty;

        /// <summary>
        /// The base URL prefix for all generated short links (required).
        /// Examples:
        /// - "https://short.example.com/"
        /// - "https://go.yourapp.com/links/"
        /// Must start with http:// or https:// and should end with a slash.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if value is empty, whitespace, or doesn't start with http(s)://</exception>
        public string BaseUrl
        {
            get => _baseUrl;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("BaseUrl is required and cannot be empty or whitespace.", nameof(value));

                var trimmed = value.Trim();

                if (!trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("BaseUrl must start with http:// or https://", nameof(value));
                }

                _baseUrl = trimmed.EndsWith("/") ? trimmed : trimmed + "/";
            }
        }

        /// <summary>
        /// Redis connection string (default: "localhost").
        /// Examples:
        /// - "localhost"
        /// - "redis.example.com:6379,password=secret,abortConnect=false"
        /// </summary>
        public string RedisConnectionString { get; set; } = "localhost";
    }
}