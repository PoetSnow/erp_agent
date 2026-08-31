using NLog;
using NLog.Web;
using NXAI.Host.API;
using NXAI.Shared;

var startAssembly = typeof(Program).Assembly;
var serviceInfo = ServiceInfo.CreateInstance(startAssembly, "NXAI.System.Repository");

try
{
    LogManager.Setup().LoadConfigurationFromAppSettings();

    var builder = WebApplication.CreateBuilder(args).AddConfiguration(serviceInfo);
    builder.Services.AddAdnc(serviceInfo, builder.Configuration);

    var app = builder.Build();
    app.UseNXAI();
    app.ChangeThreadPoolSettings()
        .UseRegistrationCenter();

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
