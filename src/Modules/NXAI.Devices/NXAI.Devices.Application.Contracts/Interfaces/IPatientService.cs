using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Contracts.Interfaces;

public interface IPatientService : IAppService
{
    /// <summary>
    /// 创建就诊人
    /// </summary>
    Task<ServiceResult<IdDto>> CreateSessionAsync(CreatePatientDto input, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页获取就诊人
    /// </summary>
    Task<PageModelDto<PatientDto>> GetPageAsync(SearchPatient input, CancellationToken cancellationToken = default);
}
