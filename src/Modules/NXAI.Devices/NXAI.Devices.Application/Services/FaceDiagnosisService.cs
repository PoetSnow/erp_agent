using System.Net;
using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Enums;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Domain.Repositories;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Services;

/// <summary>
/// 面诊应用服务：编排设备上下文、算法 Port、聚合落库与厂商网关。
/// </summary>
public sealed class FaceDiagnosisService(
    DeviceContext deviceContext,
    IDeviceRepository deviceRepo,
    IPatientRepository patientRepo,
    IFaceDiagnosisRepository faceRepo,
    IDiagnosisRouteRepository routeRepo,
    IFaceDiagnosisAlgorithmReader algorithmReader,
    IServiceRegionReader serviceRegionReader,
    IDiagnosisAnalyzeGateway analyzeGateway,
    IDiagnosisAnalyzeResultApplier resultApplier) : AbstractAppService, IFaceDiagnosisService
{
    /// <inheritdoc />
    public async Task<ServiceResult<CreateFaceDiagnosisResultDto>> CreateAsync(
        CreateFaceDiagnosisDto input,
        CancellationToken cancellationToken = default)
    {
        input.TrimStringFields();

        // ── 1. 入参校验 ──────────────────────────────────────────────
        var validationError = ValidateInput(input);
        if (validationError is not null)
        {
            return validationError;
        }

        // ── 2. 加载设备，读取服务区域（市场） ───────────────────────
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

        // ── 3. 经 Port 读取该区域面诊生效算法（Infrastructure 防腐 MasterData） ──
        var algorithm = await algorithmReader.GetActiveByRegionAsync(serviceRegionId, cancellationToken);
        if (algorithm is null)
        {
            return Problem(HttpStatusCode.BadRequest, "当前服务区域未配置生效的面诊算法，请在基础资料中维护");
        }

        // ── 4. 读取区域名称快照 ─────────────────────────────────────
        var region = await serviceRegionReader.GetByIdAsync(serviceRegionId, cancellationToken);
        var regionName = region?.Name ?? string.Empty;

        // ── 5. 校验就诊人归属当前设备 ───────────────────────────────
        var patient = await patientRepo.GetAsync(input.PatientId, cancellationToken);
        if (patient is null || patient.DeviceId != deviceContext.DeviceId)
        {
            return Problem(HttpStatusCode.BadRequest, "就诊人不存在或不属于当前设备");
        }

        // ── 6. 构建聚合根并落库（草稿） ─────────────────────────────
        var faceId = IdGenerater.GetNextId();
        var entity = FaceDiagnosis.CreateDraft(
            id: faceId,
            deviceId: deviceContext.DeviceId,
            serviceRegionId: serviceRegionId,
            serviceRegionName: regionName,
            algorithmId: algorithm.ConfigId,
            patientId: input.PatientId,
            imageFront: input.ImageFront.Trim(),
            imageLeft: input.ImageLeft.Trim(),
            imageRight: input.ImageRight.Trim(),
            remark: input.Remark?.Trim() ?? string.Empty);

        await faceRepo.InsertAsync(entity, cancellationToken);

        // 写入路由表，供后续 CAP 回调按 modality=face 定位主记录
        await DiagnosisWorkflowHelper.InsertRouteAsync(
            routeRepo,
            faceId,
            modality: "face",
            deviceId: deviceContext.DeviceId,
            algorithm: algorithm.ProviderCode,
            status: entity.Status,
            cancellationToken);

        // ── 7. 落库成功后投递 AI 分析任务 ─
        var content = DiagnosisAnalyzeContentBuilder.BuildFace(
            deviceContext.DeviceId, input.PatientId,  entity);
        var analyzeContext = AIAnalyzeContext.Create(algorithm, "face", faceId, content);

        try
        {
            var gatewayResult = await analyzeGateway.RequestAnalyzeAsync(analyzeContext, cancellationToken);
            var (success, errorMessage) = await DiagnosisWorkflowHelper.ApplyGatewayResultAsync(
                gatewayResult, resultApplier, cancellationToken);

            if (!success)
            {
                return Problem(HttpStatusCode.BadGateway, $"面诊厂商请求失败：{errorMessage}");
            }

            if (gatewayResult.IsDeferred)
            {
                var writable = await faceRepo.GetForWriteAsync(faceId, cancellationToken);
                if (writable is not null)
                {
                    writable.MarkRecognizing();
                    await faceRepo.UpdateAsync(writable, cancellationToken);
                }

                return ServiceResult(new CreateFaceDiagnosisResultDto
                {
                    FaceId = faceId,
                    Status = (int)FaceDiagnosisStatus.Recognizing,
                    Message = "面诊记录已创建，识别任务已提交"
                });
            }

            var final = await faceRepo.GetAsync(faceId, cancellationToken);
            return ServiceResult(new CreateFaceDiagnosisResultDto
            {
                FaceId = faceId,
                Status = final?.Status ?? (int)FaceDiagnosisStatus.Success,
                Message = final?.Status == (int)FaceDiagnosisStatus.Success ? "面诊识别完成" : "面诊记录已更新"
            });
        }
        catch (Exception ex)
        {
            // 网关异常时标记失败，保留已落库记录便于排查
            var writable = await faceRepo.GetForWriteAsync(faceId, cancellationToken);
            if (writable is not null)
            {
                writable.MarkFailed(ex.Message);
                await faceRepo.UpdateAsync(writable, cancellationToken);
            }

            return Problem(HttpStatusCode.BadGateway, $"面诊厂商请求失败：{ex.Message}");
        }
    }

    /// <summary>校验创建面诊必填项。</summary>
    private static ServiceResult<CreateFaceDiagnosisResultDto>? ValidateInput(CreateFaceDiagnosisDto input)
    {
        if (input.PatientId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "patientId 无效");
        }

        //if (input.BodyPartId <= 0)
        //{
        //    return Problem(HttpStatusCode.BadRequest, "bodyPartId 无效");
        //}

        if (string.IsNullOrWhiteSpace(input.ImageFront))
        {
            return Problem(HttpStatusCode.BadRequest, "正面照 imageFront 不能为空");
        }

        //if (string.IsNullOrWhiteSpace(input.ImageLeft))
        //{
        //    return Problem(HttpStatusCode.BadRequest, "左侧照 imageLeft 不能为空");
        //}

        //if (string.IsNullOrWhiteSpace(input.ImageRight))
        //{
        //    return Problem(HttpStatusCode.BadRequest, "右侧照 imageRight 不能为空");
        //}

        return null;
    }

    private static ServiceResult<CreateFaceDiagnosisResultDto> Problem(HttpStatusCode code, string detail) =>
        new(new ProblemDetails(code, detail));
}
