namespace PocketStore.WebApi.Hosting;

/// <summary>Adds the §6 response headers to every response, including error responses.</summary>
public static class SecurityHeadersMiddleware
{
    /// <summary>Registers the headers middleware; call it first so later middleware cannot skip it.</summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The same builder.</returns>
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            // OnStarting survives the exception handler clearing the response headers.
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.XContentTypeOptions = "nosniff";
                headers.XFrameOptions = "DENY";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                return Task.CompletedTask;
            });
            await next(context);
        });
}
