# \# UrlShortenerLib

# 

# \[!\[NuGet](https://img.shields.io/nuget/v/UrlShortenerLib.svg?logo=nuget\&logoColor=white)](https://www.nuget.org/packages/UrlShortenerLib)

# \[!\[NuGet Downloads](https://img.shields.io/nuget/dt/UrlShortenerLib.svg?logo=nuget\&logoColor=white)](https://www.nuget.org/packages/UrlShortenerLib)

# \[!\[.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/8.0)

# \[!\[License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

# 

# A fast, lightweight, cross-platform \*\*URL shortener library\*\* for .NET 8+ applications.

# 

# Built with performance and extensibility in mind:

# \- Base62 encoding for short, URL-safe codes

# \- Pluggable storage (Redis, in-memory, custom)

# \- Built-in redirect middleware for ASP.NET Core

# \- Configurable base URL (no localhost hardcodes)

# \- Expiration support, async-first design

# 

# Perfect for personal projects, internal tools, or embedding in larger applications.

# 

# \## Features

# 

# \- Generate short codes (base62) from sequential or custom IDs

# \- Resolve short codes back to original URLs

# \- ASP.NET Core middleware for automatic redirects

# \- Redis backend (with StackExchange.Redis)

# \- In-memory store for testing/development

# \- Expiration (TTL) support

# \- Strong validation \& early failure on misconfiguration

# \- Fully async \& cross-platform (.NET 8+)

# 

# \## Installation

# 

# Install via NuGet Package Manager Console:

# 

# ```powershell

# Install-Package UrlShortenerLib

