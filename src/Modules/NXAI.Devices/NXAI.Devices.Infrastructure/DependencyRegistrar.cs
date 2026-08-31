using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Domain.Repositories;
using NXAI.Devices.Infrastructure.Gateways;
using NXAI.Devices.Infrastructure.Persistence;
using NXAI.Devices.Infrastructure.Readers;
using NXAI.Devices.Infrastructure.Repositories;

namespace NXAI.Devices.Infrastructure;

public sealed partial class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    partial void RegisterDiagnosisTransport();

    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<IDeviceRepository, DeviceRepository>();
        services.AddScoped<ITongueDiagnosisRepository, TongueDiagnosisRepository>();
        services.AddScoped<IFaceDiagnosisRepository, FaceDiagnosisRepository>();
        services.AddScoped<IPulseDiagnosisRepository, PulseDiagnosisRepository>();
        services.AddScoped<IDiagnosisRouteRepository, DiagnosisRouteRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IServiceRegionReader, ServiceRegionReader>();
        services.AddScoped<IDeviceRegulationContextReader, DeviceRegulationContextReader>();

        RegisterDiagnosisTransport();

        AddModuleMySqlDbContext<DeviceDbContext, EntityInfo>(registerDefaultUnitOfWork: true);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, Device>(lifetime);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, TongueDiagnosis>(lifetime);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, FaceDiagnosis>(lifetime);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, FaceDiagnosisSubject>(lifetime);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, PulseDiagnosis>(lifetime);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, DiagnosisRoute>(lifetime);
        services.AddNXAIModuleEfBasicRepository<DeviceDbContext, Patient>(lifetime);
    }
}
