using NXAI.Integration.Application.Adapters;
using NXAI.Integration.Application.Cap;
using NXAI.Integration.Application.Options;
using NXAI.Integration.Application.Middleware;
using NXAI.Integration.Application.Services;
using NXAI.Integration.Application.Vendors;
using NXAI.Integration.Application.Vendors.Al;
using NXAI.Integration.Application.Vendors.Al.Macrocura;
using NXAI.Integration.Application.Vendors.Ppg;
using NXAI.Integration.Application.Vendors.Xa;
using NXAI.Shared;
using NXAI.Shared.Application.Registrar;

namespace NXAI.Integration.Application;

public sealed class DependencyRegistrar(
    IServiceCollection services,
    IServiceInfo serviceInfo,
    IConfiguration configuration,
    ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(DependencyRegistrar).Assembly;

    public override void AddApplicationServices()
    {
        services.AddAiIntegrationInternalApi(configuration);
        services.Configure<AiIntegrationDiagnosisOptions>(configuration.GetSection(AiIntegrationDiagnosisOptions.SectionName));
        services.AddScoped<DiagnosisAnalyzeStubService>();
        services.AddScoped<AlGatewayApiClient>();
        services.AddScoped<IAlVendorClient, AlVendorClient>();
        services.AddScoped<IXaVendorClient, XaVendorClient>();
        services.AddScoped<IFaceTongueVendorHandler, AlFaceTongueVendorHandler>();
        services.AddScoped<IFaceTongueVendorHandler, XaFaceTongueVendorHandler>();
        services.AddScoped<FaceTongueVendorHandlerResolver>();
        services.AddScoped<IDiagnosisAdapter, MacrocuraAAdapter>();
        services.AddScoped<DiagnosisNormalizationService>();
        services.AddScoped<TongueAnalyzeService>();
        services.AddScoped<FaceAnalyzeService>();
        services.AddSingleton<PPGWrapper>();
        services.AddScoped<PulseAnalyzeService>();

        AddCapEventBus([
            typeof(DiagnosisAnalyzeRequestedHandler),
            typeof(DiagnosisFaceAnswerRequestedHandler)
        ]);
    }
}
