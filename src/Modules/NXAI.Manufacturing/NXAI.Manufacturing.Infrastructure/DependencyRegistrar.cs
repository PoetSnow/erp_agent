using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Manufacturing.Domain.Queries;
using NXAI.Manufacturing.Domain.Repositories;
using NXAI.Manufacturing.Infrastructure.Allocators;
using NXAI.Manufacturing.Infrastructure.Persistence;
using NXAI.Manufacturing.Infrastructure.Ports;
using NXAI.Manufacturing.Infrastructure.Queries;
using NXAI.Manufacturing.Infrastructure.Readers;
using NXAI.Manufacturing.Infrastructure.Repositories;

namespace NXAI.Manufacturing.Infrastructure;

/// <summary>Manufacturing Infrastructure 层 DI 注册。</summary>
public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    /// <summary>注册 Reader、仓储、查询、分配器与 DbContext。</summary>
    public override void AddApplicationServices()
    {
        services.AddScoped<IProductReader, ProductReader>();
        services.AddScoped<IBomReader, BomReader>();
        services.AddScoped<IMaterialReader, MaterialReader>();
        services.AddScoped<IWarehouseReader, WarehouseReader>();
        services.AddScoped<IManufacturingInventoryPort, ManufacturingInventoryPort>();

        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
        services.AddScoped<IProductUnitRepository, ProductUnitRepository>();
        services.AddScoped<IWorkOrderIssueRepository, WorkOrderIssueRepository>();
        services.AddScoped<IMaterialReturnRepository, MaterialReturnRepository>();

        services.AddScoped<IWorkOrderQuery, WorkOrderQuery>();
        services.AddScoped<IProductUnitQuery, ProductUnitQuery>();
        services.AddScoped<IWorkOrderIssueQuery, WorkOrderIssueQuery>();
        services.AddScoped<IMaterialReturnQuery, MaterialReturnQuery>();

        services.AddScoped<IProductUnitSnAllocator, ProductUnitSnAllocator>();
        services.AddScoped<IMaterialReturnNumberAllocator, MaterialReturnNumberAllocator>();

        AddModuleMySqlDbContext<ManufacturingDbContext, EntityInfo>();
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, ProductUnit>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, ProductUnitComponent>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, ProductUnitTest>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, WorkOrder>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, WorkOrderIssue>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, WorkOrderIssueLine>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, WorkOrderIssueSerial>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, WorkOrderReceipt>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, MaterialReturn>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, MaterialReturnLine>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ManufacturingDbContext, MaterialReturnSerial>(lifetime);
    }
}
