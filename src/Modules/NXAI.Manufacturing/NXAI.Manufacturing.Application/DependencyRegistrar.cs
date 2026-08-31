using NXAI.Manufacturing.Application.Coordination;



namespace NXAI.Manufacturing.Application;



/// <summary>Manufacturing Application 层 DI 注册。</summary>
public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)

    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)

{

    protected override Assembly ApplicationLayerAssembly => Assembly.GetExecutingAssembly();



    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(Domain.Aggregates.ProductUnit).Assembly;



    /// <summary>注册协调器与模块应用服务。</summary>
    public override void AddApplicationServices()

    {

        services.AddScoped<ManufacturingReferenceCoordinator>();

        services.AddScoped<ManufacturingIssueCoordinator>();

        services.AddScoped<ManufacturingReturnCoordinator>();



        AddModuleApplicationServices();

    }

}


