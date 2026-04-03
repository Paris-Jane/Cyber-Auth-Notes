// =============================================================================
// PURPOSE:
//   Adds a baseline Content-Security-Policy response header to reduce XSS impact.
//   In Development, skips CSP for /swagger so OpenAPI UI scripts still run.
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Tighten or loosen CSP based on CDNs, inline styles, and frameworks.
//   - Add more headers (X-Content-Type-Options, Referrer-Policy, etc.) here.
// =============================================================================
namespace RootkitAuth.API.Infrastructure
{
    public static class SecurityHeaders
    {
        public const string ContentSecurityPolicy = "default-src 'self'; base-uri 'self'; frame-ancestors 'none'; object-src 'none'";

        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        {
            var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();
            return app.Use(async (context, next) =>
            {
                // OnStarting runs before headers are sent to the client.
                context.Response.OnStarting(() =>
                {
                    if (!(environment.IsDevelopment() && context.Request.Path.StartsWithSegments("/swagger")))
                    {
                        context.Response.Headers["Content-Security-Policy"] = ContentSecurityPolicy;
                    }

                    return Task.CompletedTask;
                });
                await next();
            });
        }

    }
}