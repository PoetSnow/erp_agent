using NXAI.Brain.Application.Middleware;
using NXAI.Brain.Application.Options;
using NXAI.Brain.Application.Persistence;
using NXAI.Brain.Application.Repositories;
using NXAI.Brain.Application.Services;
using NXAI.Shared;
using NXAI.Shared.Application.Registrar;

namespace NXAI.Brain.Application;

/// <summary>AI 大脑 Host 依赖注册：Config Store、快照解析、调理解析与 MySQL。</summary>
public sealed class DependencyRegistrar(
    IServiceCollection services,
    IServiceInfo serviceInfo,
    IConfiguration configuration,
    ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    public override void AddApplicationServices()
    {
        services.AddBrainConfigApi(configuration);
        services.AddScoped<IConfigStoreRepository, ConfigStoreRepository>();
        services.AddScoped<RegulationSnapshotReceiveService>();
        services.AddScoped<DeviceRegistryReceiveService>();
        services.AddScoped<LlmProfileReceiveService>();
        services.AddScoped<RegulationSnapshotResolver>();
        services.AddScoped<RegulationEvaluateService>();
        // LLM 体质蒸馏：PipelineType=4 时由 RegulationEvaluateService 调用；未接入真实 LLM 前返回空
        services.AddScoped<ILlmConstitutionDistiller, NullLlmConstitutionDistiller>();

        AddModuleMySqlDbContext<BrainDbContext, EntityInfo>(registerDefaultUnitOfWork: true);
    }
}
