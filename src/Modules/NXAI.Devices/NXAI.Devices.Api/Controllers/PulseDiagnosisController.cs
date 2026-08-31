using Microsoft.AspNetCore.Http;
using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Devices.API.Controllers;

/// <summary>
/// 脉诊设备 API。
/// </summary>
[Route($"{ApiSurfaces.DeviceRoutePrefix}/diagnosis/pulse")]
public sealed class PulseDiagnosisController(IPulseDiagnosisService service) : DeviceApiController
{
    /// <summary>
    /// 创建脉诊：携带 patientId、脉诊 JSON、部位 Id。
    /// </summary>
    [HttpPost("sessions")]
    [ProducesResponseType(typeof(CreatePulseDiagnosisResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CreatePulseDiagnosisResultDto>> CreateAsync(
        [FromBody] CreatePulseDiagnosisDto input,
        CancellationToken cancellationToken)
        => Result(await service.CreateAsync(input, cancellationToken));

    /// <summary>
    /// 查询脉诊会话：status + reportRawJson（CAP 异步轮询）。
    /// </summary>
    [HttpGet("sessions/{id:long}")]
    [ProducesResponseType(typeof(PulseDiagnosisSessionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PulseDiagnosisSessionDto>> GetSessionAsync(
        long id,
        CancellationToken cancellationToken)
        => Result(await service.GetSessionAsync(id, cancellationToken));
}
