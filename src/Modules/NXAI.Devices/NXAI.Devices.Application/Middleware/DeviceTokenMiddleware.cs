using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using NXAI.Devices.Application.AppServices;
using NXAI.Devices.Application.Contracts;
using System.Text.Json;

namespace NXAI.Devices.Application.Middleware;

public sealed class DeviceTokenMiddleware(RequestDelegate next)
{
    private static readonly PathString DeviceApiPrefix = new("/api/device");

    public async Task InvokeAsync(HttpContext context, DeviceSessionStore sessionStore)
    {
        if (!context.Request.Path.StartsWithSegments(DeviceApiPrefix))
        {
            await next(context);
            return;
        }

        if (IsAnonymousPath(context.Request.Path))
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(DeviceTokenDefaults.HeaderName, out var tokenValues)
            || string.IsNullOrWhiteSpace(tokenValues.ToString()))
        {
            await WriteEnvelopeErrorAsync(context, 401, "缺少设备登录标识");
            return;
        }

        var token = tokenValues.ToString().Trim();
        var session = await sessionStore.GetSessionAsync(token);
        if (session is null)
        {
            await WriteEnvelopeErrorAsync(context, 401, "设备登录标识无效");
            return;
        }

        if (session.DeviceStatus == (int)DeviceStatus.Suspended)
        {
            await WriteEnvelopeErrorAsync(context, 403, "设备已冻结");
            return;
        }

        if (!session.UsageEnabled)
        {
            await WriteEnvelopeErrorAsync(context, 403, "设备尚未开通使用");
            return;
        }

        var deviceContext = context.RequestServices.GetRequiredService<DeviceContext>();
        deviceContext.DeviceId = session.DeviceId;
        deviceContext.ProductSn = session.ProductSn;
        deviceContext.UsageEnabled = session.UsageEnabled;
        deviceContext.Activated = session.Activated;

        await next(context);
    }

    private static bool IsAnonymousPath(PathString path)
    {
        var value = path.Value ?? string.Empty;
        return value.EndsWith("/product", StringComparison.OrdinalIgnoreCase);
    }

    private static Task WriteEnvelopeErrorAsync(HttpContext context, int code, string message)
    {
        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = "application/json; charset=utf-8";
        return context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            code,
            result = (object?)null,
            message,
            success = false
        }));
    }
}

public sealed class DeviceTokenMiddlewareStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) =>
        app =>
        {
            app.UseMiddleware<DeviceTokenMiddleware>();
            next(app);
        };
}
