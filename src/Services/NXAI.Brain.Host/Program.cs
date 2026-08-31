using NLog;
using NLog.Web;
using NXAI.AI.Brain.Host;
using NXAI.Brain.Application.Middleware;
using NXAI.Shared;

var startAssembly = typeof(Program).Assembly;
var serviceInfo = ServiceInfo.CreateInstance(startAssembly, "NXAI.AI.Brain");

try
{
    LogManager.Setup().LoadConfigurationFromAppSettings();

    var builder = WebApplication.CreateBuilder(args).AddConfiguration(serviceInfo);
    builder.Services.AddAdnc(serviceInfo, builder.Configuration);

    var app = builder.Build();
    app.UseNXAI();
    app.UseBrainConfigApi();
    app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "ai-brain" }));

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
