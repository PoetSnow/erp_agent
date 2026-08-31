using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Enums;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Domain.Repositories;
using System.Text.Json;

namespace NXAI.Devices.Application.Services;

/// <summary>
/// 脉诊应用服务：编排设备上下文、算法 Port、聚合落库与厂商网关。
/// </summary>
public sealed class PulseDiagnosisService(
    DeviceContext deviceContext,
    IDeviceRepository deviceRepo,
    IPatientRepository patientRepo,
    IPulseDiagnosisRepository pulseRepo,
    IDiagnosisRouteRepository routeRepo,
    IPulseDiagnosisAlgorithmReader algorithmReader,
    IServiceRegionReader serviceRegionReader,
    IDiagnosisAnalyzeGateway analyzeGateway,
    IDiagnosisAnalyzeResultApplier resultApplier) : AbstractAppService, IPulseDiagnosisService
{
    /// <inheritdoc />
    public async Task<ServiceResult<CreatePulseDiagnosisResultDto>> CreateAsync(
        CreatePulseDiagnosisDto input,
        CancellationToken cancellationToken = default)
    {
        input.TrimStringFields();

        var validationError = ValidateInput(input);
        if (validationError is not null)
        {
            return validationError;
        }

        var device = await deviceRepo.GetAsync(deviceContext.DeviceId, cancellationToken);
        if (device is null)
        {
            return Problem(HttpStatusCode.NotFound, "设备不存在");
        }

        if (!device.ServiceRegionId.HasValue || device.ServiceRegionId.Value <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "设备未绑定服务区域，请联系运营配置市场");
        }

        var serviceRegionId = device.ServiceRegionId.Value;

        var algorithm = await algorithmReader.GetActiveByRegionAsync(serviceRegionId, cancellationToken);
        if (algorithm is null)
        {
            return Problem(HttpStatusCode.BadRequest, "当前服务区域未配置生效的脉诊算法，请在基础资料中维护");
        }

        var region = await serviceRegionReader.GetByIdAsync(serviceRegionId, cancellationToken);
        var regionName = region?.Name ?? string.Empty;

        var patient = await patientRepo.GetAsync(input.PatientId, cancellationToken);
        if (patient is null || patient.DeviceId != deviceContext.DeviceId)
        {
            return Problem(HttpStatusCode.BadRequest, "就诊人不存在或不属于当前设备");
        }

        var pulseId = IdGenerater.GetNextId();
        var entity = PulseDiagnosis.CreateDraft(
            id: pulseId,
            deviceId: deviceContext.DeviceId,
            serviceRegionId: serviceRegionId,
            serviceRegionName: regionName,
            algorithmId: algorithm.ConfigId,
            patientId: input.PatientId,
            bodyPartId: input.BodyPartId,
            pulsePayloadJson: input.PulsePayload.Trim(),
            pulseLeftJson: string.IsNullOrWhiteSpace(input.PulseLeft) ? null : input.PulseLeft.Trim(),
            pulseRightJson: string.IsNullOrWhiteSpace(input.PulseRight) ? null : input.PulseRight.Trim(),
            remark: input.Remark?.Trim() ?? string.Empty);

        await pulseRepo.InsertAsync(entity, cancellationToken);

        await DiagnosisWorkflowHelper.InsertRouteAsync(
            routeRepo,
            pulseId,
            modality: "pulse",
            deviceId: deviceContext.DeviceId,
            algorithm: algorithm.ProviderCode,
            status: entity.Status,
            cancellationToken);

        var content = DiagnosisAnalyzeContentBuilder.BuildPulse(
            deviceContext.DeviceId, input.PatientId,entity);
        var analyzeContext = AIAnalyzeContext.Create(algorithm, "pulse", pulseId, content);

        try
        {
            var gatewayResult = await analyzeGateway.RequestAnalyzeAsync(analyzeContext, cancellationToken);
            var (success, errorMessage) = await DiagnosisWorkflowHelper.ApplyGatewayResultAsync(
                gatewayResult, resultApplier, cancellationToken);

            if (!success)
            {
                return Problem(HttpStatusCode.BadGateway, $"脉诊厂商请求失败：{errorMessage}");
            }

            if (gatewayResult.IsDeferred)
            {
                var writable = await pulseRepo.GetForWriteAsync(pulseId, cancellationToken);
                if (writable is not null)
                {
                    writable.MarkRecognizing();
                    await pulseRepo.UpdateAsync(writable, cancellationToken);
                }

                return ServiceResult(new CreatePulseDiagnosisResultDto
                {
                    PulseId = pulseId,
                    Status = (int)PulseDiagnosisStatus.Recognizing,
                    Message = "脉诊记录已创建，识别任务已提交"
                });
            }

            var final = await pulseRepo.GetAsync(pulseId, cancellationToken);
            return ServiceResult(new CreatePulseDiagnosisResultDto
            {
                PulseId = pulseId,
                Status = final?.Status ?? (int)PulseDiagnosisStatus.Success,
                Message = final?.Status == (int)PulseDiagnosisStatus.Success ? "脉诊识别完成" : "脉诊记录已更新"
            });
        }
        catch (Exception ex)
        {
            var writable = await pulseRepo.GetForWriteAsync(pulseId, cancellationToken);
            if (writable is not null)
            {
                writable.MarkFailed(ex.Message);
                await pulseRepo.UpdateAsync(writable, cancellationToken);
            }

            return Problem(HttpStatusCode.BadGateway, $"脉诊厂商请求失败：{ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult<PulseDiagnosisSessionDto>> GetSessionAsync(
        long pulseId,
        CancellationToken cancellationToken = default)
    {
        if (pulseId <= 0)
        {
            return ProblemSession(HttpStatusCode.BadRequest, "pulseId 无效");
        }

        var entity = await pulseRepo.GetAsync(pulseId, cancellationToken);
        if (entity is null || entity.DeviceId != deviceContext.DeviceId)
        {
            return ProblemSession(HttpStatusCode.NotFound, "脉诊记录不存在");
        }

        return ServiceResult(new PulseDiagnosisSessionDto
        {
            PulseId = entity.Id,
            Status = entity.Status,
            ReportRawJson = entity.ReportRawJson,
        });
    }

    private static ServiceResult<CreatePulseDiagnosisResultDto>? ValidateInput(CreatePulseDiagnosisDto input)
    {
        if (input.PatientId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "patientId 无效");
        }

        if (input.BodyPartId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "bodyPartId 无效");
        }

        if (string.IsNullOrWhiteSpace(input.PulsePayload))
        {
            return Problem(HttpStatusCode.BadRequest, "pulsePayload 不能为空");
        }

        try
        {
            using var _ = JsonDocument.Parse(input.PulsePayload);
        }
        catch (JsonException)
        {
            return Problem(HttpStatusCode.BadRequest, "pulsePayload 不是合法 JSON");
        }

        return null;
    }

    private static ServiceResult<CreatePulseDiagnosisResultDto> Problem(HttpStatusCode code, string detail) =>
        new(new ProblemDetails(code, detail));

    private static ServiceResult<PulseDiagnosisSessionDto> ProblemSession(HttpStatusCode code, string detail) =>
        new(new ProblemDetails(code, detail));
}
