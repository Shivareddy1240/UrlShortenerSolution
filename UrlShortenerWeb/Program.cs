using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using System.IO;
using UrlShortenerLib;

var builder = WebApplication.CreateBuilder(args);

// ────────────────────────────────────────────────
// Register UrlShortener using the new extension
// ────────────────────────────────────────────────
// From code:
builder.Services.AddUrlShortener(options =>
 {
     builder.Configuration.GetSection("UrlShortener").Bind(options);
 });

// ────────────────────────────────────────────────
// Swagger setup
// ────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "URL Shortener API",
        Version = "v1",
        Description = "Simple URL shortener with redirects and Redis storage"
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// ────────────────────────────────────────────────
// Middleware
// ────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "URL Shortener API v1");
        c.RoutePrefix = string.Empty;  // Swagger at root
    });
}

// app.UseHttpsRedirection();  // Comment if causing issues

app.UseMiddleware<UrlShortenerMiddleware>();
app.UseCors("AllowAll");

// ────────────────────────────────────────────────
// Endpoints
// ────────────────────────────────────────────────
app.MapPost("/shorten", async (UrlShortener shortener, [FromQuery] string url) =>
{
    if (string.IsNullOrWhiteSpace(url))
        return Results.BadRequest("Missing or empty 'url' query parameter");

    if (!Uri.TryCreate(url, UriKind.Absolute, out _))
        return Results.BadRequest("Invalid URL format");

    var shortUrl = await shortener.ShortenAsync(url.Trim(), DateTime.UtcNow.AddDays(30));
    return Results.Ok(new { shortUrl });
})
.WithName("ShortenUrl")
.WithSummary("Shorten a long URL")
.WithDescription("Example: POST /shorten?url=https://example.com/very/long/url");

app.MapGet("/", () => "API running. Visit / for Swagger docs.");

app.Run();