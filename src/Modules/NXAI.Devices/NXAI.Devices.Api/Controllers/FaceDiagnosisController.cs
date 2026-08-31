using Microsoft.AspNetCore.Http;
using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Devices.API.Controllers;

/// <summary>
/// 面诊设备 API。
/// </summary>
[Route($"{ApiSurfaces.DeviceRoutePrefix}/diagnosis/face")]
public sealed class FaceDiagnosisController(IFaceDiagnosisService service) : DeviceApiController
{
    /// <summary>
    /// 创建面诊：携带 patientId、三张面照、部位 Id。
    /// </summary>
    [HttpPost("sessions")]
    [ProducesResponseType(typeof(CreateFaceDiagnosisResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CreateFaceDiagnosisResultDto>> CreateAsync(
        [FromBody] CreateFaceDiagnosisDto input,
        CancellationToken cancellationToken)
        => Result(await service.CreateAsync(input, cancellationToken));
}
