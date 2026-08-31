using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Infra.Repository.Interceptor;
using NXAI.Shared.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Contracts.Interfaces;

/// <summary>
/// 面诊应用服务。
/// </summary>
public interface IFaceDiagnosisService : IAppService
{
    /// <summary>
    /// 创建面诊：校验设备区域与面诊算法 → 落库 → 触发厂商首轮分析（网关占位）。
    /// </summary>
    [UnitOfWork(Distributed = true)]
    Task<ServiceResult<CreateFaceDiagnosisResultDto>> CreateAsync(
        CreateFaceDiagnosisDto input,
        CancellationToken cancellationToken = default);
}
