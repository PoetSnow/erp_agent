using NXAI.Product.Domain.Aggregates;
using NXAI.Product.Domain.Queries;
using NXAI.Product.Domain.Repositories;
using NXAI.Product.Application.Contracts.Interfaces;
using NXAI.Product.Infrastructure.Enrichers;
using NXAI.Product.Infrastructure.Persistence;
using ProductEntity = NXAI.Product.Domain.Aggregates.Product;
using NXAI.Product.Infrastructure.Queries;
using NXAI.Product.Infrastructure.Repositories;

namespace NXAI.Product.Infrastructure;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<IProductDtoEnricher, ProductDtoEnricher>();
        services.AddScoped<IBomDtoEnricher, BomDtoEnricher>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IBomRepository, BomRepository>();
        services.AddScoped<IBomLineRepository, BomLineRepository>();

        services.AddScoped<IProductQuery, ProductQuery>();
        services.AddScoped<IBomQuery, BomQuery>();
        services.AddScoped<IBomLineQuery, BomLineQuery>();

        AddModuleMySqlDbContext<ProductDbContext, EntityInfo>(registerDefaultUnitOfWork: true);
        services.AddNXAIModuleEfBasicRepository<ProductDbContext, ProductEntity>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ProductDbContext, Bom>(lifetime);
        services.AddNXAIModuleEfBasicRepository<ProductDbContext, BomLine>(lifetime);
    }
}
