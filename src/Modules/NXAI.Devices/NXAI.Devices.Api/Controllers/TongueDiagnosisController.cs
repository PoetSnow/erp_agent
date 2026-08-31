using Microsoft.AspNetCore.Http;
using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Devices.API.Controllers;

/// <summary>
/// 舌诊设备 API。
/// </summary>
[Route($"{ApiSurfaces.DeviceRoutePrefix}/diagnosis/tongue")]
public sealed class TongueDiagnosisController(ITongueDiagnosisService service) : DeviceApiController
{
    /// <summary>
    /// 创建舌诊：携带 patientId、舌面/舌底图、部位 Id。
    /// </summary>
    [HttpPost("sessions")]
    [ProducesResponseType(typeof(CreateTongueDiagnosisResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CreateTongueDiagnosisResultDto>> CreateAsync(
        [FromBody] CreateTongueDiagnosisDto input,
        CancellationToken cancellationToken)
        => Result(await service.CreateAsync(input, cancellationToken));
}
