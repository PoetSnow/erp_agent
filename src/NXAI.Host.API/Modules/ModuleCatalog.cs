using System.Reflection;

namespace NXAI.Host.API.Modules;

/// <summary>
/// Lists modules loaded by the monolith Host. Add a new entry when introducing a bounded context.
/// </summary>
public static class ModuleCatalog
{
    /// <summary>
    /// Application-layer dependency registrars (one per module).
    /// </summary>
    public static IReadOnlyList<Type> ApplicationRegistrarTypes { get; } =
    [
        typeof(NXAI.System.Application.DependencyRegistrar),
        typeof(NXAI.MasterData.Application.DependencyRegistrar),
        typeof(NXAI.Customer.Infrastructure.DependencyRegistrar),
        typeof(NXAI.Customer.Application.DependencyRegistrar),
        typeof(NXAI.Product.Infrastructure.DependencyRegistrar),
        typeof(NXAI.Product.Application.DependencyRegistrar),
        typeof(NXAI.Sales.Infrastructure.DependencyRegistrar),
        typeof(NXAI.Sales.Application.DependencyRegistrar),
        typeof(NXAI.SupplyChain.Infrastructure.DependencyRegistrar),
        typeof(NXAI.SupplyChain.Application.DependencyRegistrar),
        typeof(NXAI.Manufacturing.Infrastructure.DependencyRegistrar),
        typeof(NXAI.Manufacturing.Application.DependencyRegistrar),
        typeof(NXAI.Devices.Infrastructure.DependencyRegistrar),
        typeof(NXAI.Devices.Application.DependencyRegistrar),
    ];

    /// <summary>
    /// Application assemblies scanned for <see cref="NXAI.Shared.Application.Registrar.AbstractApplicationDependencyRegistrar"/>.
    /// </summary>
    public static IReadOnlyList<Assembly> ApplicationAssemblies { get; } =
    [
        typeof(NXAI.System.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.MasterData.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.Customer.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.Product.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.Sales.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.SupplyChain.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.Manufacturing.Application.DependencyRegistrar).Assembly,
        typeof(NXAI.Devices.Application.DependencyRegistrar).Assembly,
    ];

    /// <summary>
    /// API assemblies that contain controllers for this Host.
    /// </summary>
    public static IReadOnlyList<Assembly> ApiAssemblies { get; } =
    [
        typeof(NXAI.System.API.Controllers.AccountController).Assembly,
        typeof(NXAI.MasterData.API.Controllers.SuppliersController).Assembly,
        typeof(NXAI.Customer.API.Controllers.RegulationStrategiesController).Assembly,
        typeof(NXAI.Product.API.Controllers.ProductsController).Assembly,
        typeof(NXAI.Sales.API.Controllers.SalesOrdersController).Assembly,
        typeof(NXAI.SupplyChain.API.Controllers.PurchaseOrdersController).Assembly,
        typeof(NXAI.Manufacturing.API.Controllers.WorkOrdersController).Assembly,
        typeof(NXAI.Devices.API.Controllers.DeviceProductController).Assembly,
    ];
}
