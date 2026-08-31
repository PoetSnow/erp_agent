using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Domain.Aggregates;
using System.Reflection;

namespace NXAI.SupplyChain.Application;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => Assembly.GetExecutingAssembly();

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(PurchaseOrder).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<InventoryReferenceCoordinator>();
        services.AddScoped<SupplyChainReferenceCoordinator>();
        services.AddScoped<StockOutboundCoordinator>();
        services.AddScoped<StockInboundContextLoader>();

        AddModuleApplicationServices();
    }
}
