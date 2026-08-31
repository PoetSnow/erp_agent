using Microsoft.AspNetCore.Http;
using NXAI.Shared.Application.Contracts.Dtos;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Devices.API.Controllers;

[Route($"{ApiSurfaces.DeviceRoutePrefix}/patient")]
public sealed class PatientController(IPatientService service) : DeviceApiController
{
    [HttpPost("create")]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] CreatePatientDto input, CancellationToken cancellationToken)
        => Result(await service.CreateSessionAsync(input, cancellationToken));

    [HttpGet]
    [ProducesResponseType(typeof(PageModelDto<PatientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<PatientDto>>> GetPageAsync([FromQuery] SearchPatient input, CancellationToken cancellationToken)
        => await service.GetPageAsync(input, cancellationToken);
}
