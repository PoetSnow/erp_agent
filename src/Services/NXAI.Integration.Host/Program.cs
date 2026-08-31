using NLog;
using NLog.Web;
using NXAI.AI.Integration.Host;
using NXAI.Integration.Application.Middleware;
using NXAI.Shared;

var startAssembly = typeof(Program).Assembly;
var serviceInfo = ServiceInfo.CreateInstance(startAssembly, "NXAI.AI.Integration");

try
{
    LogManager.Setup().LoadConfigurationFromAppSettings();

    var builder = WebApplication.CreateBuilder(args).AddConfiguration(serviceInfo);
    builder.Services.AddAdnc(serviceInfo, builder.Configuration);

    var app = builder.Build();
    app.UseNXAI();
    app.UseAiIntegrationInternalApi();
    app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "ai-integration" }));

    await app.RunAsync();
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
finally
{
    LogManager.Shutdown();
}
