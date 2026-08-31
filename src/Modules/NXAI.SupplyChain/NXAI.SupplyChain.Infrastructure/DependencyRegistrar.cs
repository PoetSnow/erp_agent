using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Queries;
using NXAI.SupplyChain.Domain.Repositories;
using NXAI.SupplyChain.Infrastructure.Allocators;
using NXAI.SupplyChain.Infrastructure.Persistence;
using NXAI.SupplyChain.Infrastructure.Ports;
using NXAI.SupplyChain.Infrastructure.Queries;
using NXAI.SupplyChain.Infrastructure.Readers;
using NXAI.SupplyChain.Infrastructure.Repositories;

namespace NXAI.SupplyChain.Infrastructure;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<ISupplierReader, SupplierReader>();
        services.AddScoped<IMaterialReader, MaterialReader>();
        services.AddScoped<IProductReader, ProductReader>();
        services.AddScoped<IWarehouseReader, WarehouseReader>();
        services.AddScoped<IUnitReader, UnitReader>();
        services.AddScoped<IInventoryBalanceReader, InventoryBalanceReader>();
        services.AddScoped<IInventorySerialReader, InventorySerialReader>();
        services.AddScoped<IStockInboundContextReader, StockInboundContextReader>();
        services.AddScoped<ISalesFulfillmentReader, SalesFulfillmentReader>();
        services.AddScoped<ISalesFulfillmentPort, SalesFulfillmentPort>();
        services.AddScoped<IDeviceLifecyclePort, DeviceLifecyclePort>();
        services.AddScoped<IInventoryLedgerPort, InventoryLedgerPort>();
        services.AddScoped<IInventorySerialPort, InventorySerialPort>();

        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<IStockInboundRepository, StockInboundRepository>();
        services.AddScoped<IStockOutboundRepository, StockOutboundRepository>();
        services.AddScoped<IPurchaseReturnRepository, PurchaseReturnRepository>();

        services.AddScoped<IPurchaseOrderQuery, PurchaseOrderQuery>();
        services.AddScoped<IStockInboundQuery, StockInboundQuery>();
        services.AddScoped<IStockOutboundQuery, StockOutboundQuery>();
        services.AddScoped<IPurchaseReturnQuery, PurchaseReturnQuery>();
        services.AddScoped<IInventoryQuery, InventoryQuery>();
        services.AddScoped<IInventoryQueryService, InventoryQueryAppService>();
        services.AddScoped<ISalesOutboundQueryService, SalesOutboundQueryAppService>();

        services.AddScoped<IPurchaseOrderNumberAllocator, PurchaseOrderNumberAllocator>();
        services.AddScoped<IStockInboundNumberAllocator, StockInboundNumberAllocator>();
        services.AddScoped<IStockOutboundNumberAllocator, StockOutboundNumberAllocator>();
        services.AddScoped<IPurchaseReturnNumberAllocator, PurchaseReturnNumberAllocator>();

        AddModuleMySqlDbContext<SupplyChainDbContext, EntityInfo>(registerDefaultUnitOfWork: true);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, PurchaseOrder>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, StockInbound>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, Domain.Entities.InventoryBalance>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, Domain.Entities.StockTransaction>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, Domain.Entities.InventorySerial>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, Domain.Entities.StockInboundSerial>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, PurchaseReturn>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, PurchaseReturnSerial>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, StockOutbound>(lifetime);
        services.AddNXAIModuleEfBasicRepository<SupplyChainDbContext, Domain.Entities.StockOutboundSerial>(lifetime);
    }
}
