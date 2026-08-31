using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Infra.Repository.Interceptor;
using NXAI.Shared.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Contracts.Interfaces;

/// <summary>
/// 脉诊应用服务。
/// </summary>
public interface IPulseDiagnosisService : IAppService
{
    /// <summary>
    /// 创建脉诊：校验设备区域与脉诊算法 → 落库 → 触发厂商分析（网关占位）。
    /// </summary>
    [UnitOfWork(Distributed = true)]
    Task<ServiceResult<CreatePulseDiagnosisResultDto>> CreateAsync(
        CreatePulseDiagnosisDto input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 按 pulseId 查询会话状态与报告 JSON。
    /// </summary>
    Task<ServiceResult<PulseDiagnosisSessionDto>> GetSessionAsync(
        long pulseId,
        CancellationToken cancellationToken = default);
}
