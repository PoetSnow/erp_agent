using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Infra.Repository.Interceptor;
using NXAI.Shared.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Contracts.Interfaces;

/// <summary>
/// 舌诊应用服务。
/// </summary>
public interface ITongueDiagnosisService : IAppService
{
    /// <summary>
    /// 创建舌诊：校验设备区域与舌诊算法 → 落库 → 触发厂商分析（网关占位）。
    /// </summary>
    [UnitOfWork(Distributed = true)]
    Task<ServiceResult<CreateTongueDiagnosisResultDto>> CreateAsync(
        CreateTongueDiagnosisDto input,
        CancellationToken cancellationToken = default);
}
