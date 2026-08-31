using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Ports;
using NXAI.Sales.Domain.Queries;
using NXAI.Sales.Domain.Repositories;
using NXAI.Sales.Infrastructure.Allocators;
using NXAI.Sales.Infrastructure.Persistence;
using NXAI.Sales.Infrastructure.Queries;
using NXAI.Sales.Infrastructure.Readers;
using NXAI.Sales.Application.Contracts.Interfaces;
using NXAI.Sales.Infrastructure.Repositories;

namespace NXAI.Sales.Infrastructure;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<IServiceRegionReader, ServiceRegionReader>();
        services.AddScoped<IProductReader, ProductReader>();
        services.AddScoped<IUnitReader, UnitReader>();
        services.AddScoped<ISalesKitBomReader, SalesKitBomReader>();
        services.AddScoped<IOutboundBlockReader, OutboundBlockReader>();

        services.AddScoped<ISalesOrderRepository, SalesOrderRepository>();
        services.AddScoped<ISalesOrderQuery, SalesOrderQuery>();
        services.AddScoped<ISalesFulfillmentQuery, SalesFulfillmentQuery>();
        services.AddScoped<ISalesFulfillmentQueryService, SalesFulfillmentQueryAppService>();
        services.AddScoped<ISalesOrderNumberAllocator, SalesOrderNumberAllocator>();

        AddModuleMySqlDbContext<SalesDbContext, EntityInfo>(registerDefaultUnitOfWork: true);
        services.AddNXAIModuleEfBasicRepository<SalesDbContext, SalesOrder>(lifetime);
    }
}
