using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NXAI.Brain.Application.Options;

namespace NXAI.Brain.Application.Middleware;

/// <summary>
/// Brain Config API Key 校验（与 Customer BrainRegulationConfigClient 的 X-Api-Key 对齐）。
/// </summary>
public sealed class BrainConfigApiKeyMiddleware(RequestDelegate next, IOptions<BrainConfigApiOptions> options)
{
    public const string HeaderName = "X-Api-Key";

    public async Task InvokeAsync(HttpContext context)
    {
        var configuredKey = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            await next(context);
            return;
        }

        if (context.Request.Path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase)
            || context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var provided)
            || !string.Equals(provided.ToString(), configuredKey, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { title = "Unauthorized", detail = "Invalid or missing X-Api-Key" });
            return;
        }

        await next(context);
    }
}

public static class BrainConfigApiMiddlewareExtensions
{
    public static IServiceCollection AddBrainConfigApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BrainConfigApiOptions>(configuration.GetSection(BrainConfigApiOptions.SectionName));
        return services;
    }

    public static IApplicationBuilder UseBrainConfigApi(this IApplicationBuilder app) =>
        app.UseMiddleware<BrainConfigApiKeyMiddleware>();
}
