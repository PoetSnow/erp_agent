using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Domain.Repositories;

namespace NXAI.Devices.Application.Services;

/// <summary>
/// 舌诊应用服务：编排设备上下文、算法 Port、聚合落库与厂商网关。
/// </summary>
public sealed class TongueDiagnosisService(
    DeviceContext deviceContext,
    IDeviceRepository deviceRepo,
    IPatientRepository patientRepo,
    ITongueDiagnosisRepository tongueRepo,
    IDiagnosisRouteRepository routeRepo,
    ITongueDiagnosisAlgorithmReader algorithmReader,
    IServiceRegionReader serviceRegionReader,
    IDiagnosisAnalyzeGateway analyzeGateway,
    IDiagnosisAnalyzeResultApplier resultApplier) : AbstractAppService, ITongueDiagnosisService
{
    /// <inheritdoc />
    public async Task<ServiceResult<CreateTongueDiagnosisResultDto>> CreateAsync(
        CreateTongueDiagnosisDto input,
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
            return Problem(HttpStatusCode.BadRequest, "当前服务区域未配置生效的舌诊算法，请在基础资料中维护");
        }

        var region = await serviceRegionReader.GetByIdAsync(serviceRegionId, cancellationToken);
        var regionName = region?.Name ?? string.Empty;

        var patient = await patientRepo.GetAsync(input.PatientId, cancellationToken);
        if (patient is null || patient.DeviceId != deviceContext.DeviceId)
        {
            return Problem(HttpStatusCode.BadRequest, "就诊人不存在或不属于当前设备");
        }

        var tongueId = IdGenerater.GetNextId();
        var entity = TongueDiagnosis.CreateDraft(
            id: tongueId,
            deviceId: deviceContext.DeviceId,
            serviceRegionId: serviceRegionId,
            serviceRegionName: regionName,
            algorithmId: algorithm.ConfigId,
            patientId: input.PatientId,
            imageFront: input.ImageFront.Trim(),
            imageBottom: input.ImageBottom.Trim(),
            remark: input.Remark?.Trim() ?? string.Empty);

        await tongueRepo.InsertAsync(entity, cancellationToken);

        await DiagnosisWorkflowHelper.InsertRouteAsync(
            routeRepo,
            tongueId,
            modality: "tongue",
            deviceId: deviceContext.DeviceId,
            algorithm: algorithm.ProviderCode,
            status: entity.Status,
            cancellationToken);

        var content = DiagnosisAnalyzeContentBuilder.BuildTongue(
            deviceContext.DeviceId, input.PatientId, entity);
        var analyzeContext = AIAnalyzeContext.Create(algorithm, "tongue", tongueId, content);

        try
        {
            var gatewayResult = await analyzeGateway.RequestAnalyzeAsync(analyzeContext, cancellationToken);
            var (success, errorMessage) = await DiagnosisWorkflowHelper.ApplyGatewayResultAsync(
                gatewayResult, resultApplier, cancellationToken);

            if (!success)
            {
                return Problem(HttpStatusCode.BadGateway, $"舌诊厂商请求失败：{errorMessage}");
            }

            if (gatewayResult.IsDeferred)
            {
                var writable = await tongueRepo.GetForWriteAsync(tongueId, cancellationToken);
                if (writable is not null)
                {
                    writable.MarkRecognizing();
                    await tongueRepo.UpdateAsync(writable, cancellationToken);
                }

                return ServiceResult(new CreateTongueDiagnosisResultDto
                {
                    TongueId = tongueId,
                    Status = (int)TongueDiagnosisStatus.Recognizing,
                    Message = "舌诊记录已创建，识别任务已提交"
                });
            }

            var final = await tongueRepo.GetAsync(tongueId, cancellationToken);
            return ServiceResult(new CreateTongueDiagnosisResultDto
            {
                TongueId = tongueId,
                Status = final?.Status ?? (int)TongueDiagnosisStatus.Success,
                Message = final?.Status == (int)TongueDiagnosisStatus.Success ? "舌诊识别完成" : "舌诊记录已更新"
            });
        }
        catch (Exception ex)
        {
            var writable = await tongueRepo.GetForWriteAsync(tongueId, cancellationToken);
            if (writable is not null)
            {
                writable.MarkFailed(ex.Message);
                await tongueRepo.UpdateAsync(writable, cancellationToken);
            }

            return Problem(HttpStatusCode.BadGateway, $"舌诊厂商请求失败：{ex.Message}");
        }
    }

    private static ServiceResult<CreateTongueDiagnosisResultDto>? ValidateInput(CreateTongueDiagnosisDto input)
    {
        if (input.PatientId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "patientId 无效");
        }

        if (input.BodyPartId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "bodyPartId 无效");
        }

        if (string.IsNullOrWhiteSpace(input.ImageFront))
        {
            return Problem(HttpStatusCode.BadRequest, "舌面图 imageFront 不能为空");
        }

        if (string.IsNullOrWhiteSpace(input.ImageBottom))
        {
            return Problem(HttpStatusCode.BadRequest, "舌底图 imageBottom 不能为空");
        }

        return null;
    }

    private static ServiceResult<CreateTongueDiagnosisResultDto> Problem(HttpStatusCode code, string detail) =>
        new(new ProblemDetails(code, detail));
}
