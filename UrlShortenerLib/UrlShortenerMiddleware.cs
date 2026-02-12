using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace UrlShortenerLib
{
    public class UrlShortenerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly UrlShortener _shortener;

        public UrlShortenerMiddleware(RequestDelegate next, UrlShortener shortener)
        {
            _next = next;
            _shortener = shortener;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? path = context.Request.Path.Value?.TrimStart('/');
            if (!string.IsNullOrEmpty(path))
            {
                string? originalUrl = await _shortener.ResolveAsync(path);
                if (!string.IsNullOrEmpty(originalUrl))
                {
                    context.Response.Redirect(originalUrl, permanent: false);
                    return;
                }
            }
            await _next(context);
        }
    }
}