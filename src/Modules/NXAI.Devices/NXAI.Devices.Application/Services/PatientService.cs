using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;
using NXAI.Shared.Application.Contracts.Dtos;
using NXAI.Shared.Application.Extensions;

namespace NXAI.Devices.Application.Services;

public sealed class PatientService(
    DeviceContext deviceContext,
    IPatientRepository patientRepo) : AbstractAppService, IPatientService
{
    public async Task<ServiceResult<IdDto>> CreateSessionAsync(
        CreatePatientDto input,
        CancellationToken cancellationToken = default)
    {
        input.TrimStringFields();

        if (string.IsNullOrWhiteSpace(input.PatientName))
        {
            return Problem(HttpStatusCode.BadRequest, "就诊人姓名不能为空");
        }

        if (input.DeviceId > 0 && input.DeviceId != deviceContext.DeviceId)
        {
            return Problem(HttpStatusCode.Forbidden, "设备标识不匹配");
        }

        var entity = Mapper.Map<Patient>(input, IdGenerater.GetNextId());
        entity.DeviceId = deviceContext.DeviceId;
        entity.PatientName = input.PatientName.Trim();
        entity.Gender = input.Gender?.Trim() ?? string.Empty;

        await patientRepo.InsertAsync(entity, cancellationToken);
        return new IdDto(entity.Id);
    }

    public async Task<PageModelDto<PatientDto>> GetPageAsync(
        SearchPatient input,
        CancellationToken cancellationToken = default)
    {
        input.TrimStringFields();

        if (input.DeviceId > 0 && input.DeviceId != deviceContext.DeviceId)
        {
            return new PageModelDto<PatientDto>(input);
        }

        var (items, total) = await patientRepo.SearchAsync(
            deviceContext.DeviceId,
            input.Keywords,
            input.SkipRows(),
            input.PageSize,
            cancellationToken);

        if (total == 0)
        {
            return new PageModelDto<PatientDto>(input);
        }

        var dtos = Mapper.Map<List<PatientDto>>(items);
        return new PageModelDto<PatientDto>(input, dtos, total);
    }
}
