using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;
using System.Text.Json;

namespace NXAI.Devices.Application.Services;

/// <summary>
/// 诊测 AI 结果落库（CAP Subscriber 与 HTTP 同步路径共用）。
/// </summary>
public sealed class DiagnosisAnalyzeResultApplier(
    IDiagnosisRouteRepository routeRepo,
    ITongueDiagnosisRepository tongueRepo,
    IFaceDiagnosisRepository faceRepo,
    IPulseDiagnosisRepository pulseRepo) : IDiagnosisAnalyzeResultApplier
{
    public Task ApplyCompletedAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken = default) =>
        ApplyCompletedCoreAsync(message, cancellationToken);

    public Task ApplyFailedAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken = default) =>
        ApplyFailedCoreAsync(message, cancellationToken);

    private async Task ApplyCompletedCoreAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken)
    {
        var route = await routeRepo.GetByRouteIdAsync(message.SessionId, cancellationToken);
        if (route is null)
        {
            return;
        }

        switch (route.Modality.ToLowerInvariant())
        {
            case "tongue":
                await ApplyTongueCompletedAsync(message, cancellationToken);
                break;
            case "face":
                await ApplyFaceCompletedAsync(message, cancellationToken);
                break;
            case "pulse":
                await ApplyPulseCompletedAsync(message, cancellationToken);
                break;
        }

        route.Status = MapRouteStatus(message.Status);
        route.ModifyTime = DateTime.UtcNow;
        await routeRepo.UpdateAsync(route, cancellationToken);
    }

    private async Task ApplyFailedCoreAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken)
    {
        var route = await routeRepo.GetByRouteIdAsync(message.SessionId, cancellationToken);
        if (route is null)
        {
            return;
        }

        switch (route.Modality.ToLowerInvariant())
        {
            case "tongue":
                await ApplyTongueFailedAsync(message, cancellationToken);
                break;
            case "face":
                await ApplyFaceFailedAsync(message, cancellationToken);
                break;
            case "pulse":
                await ApplyPulseFailedAsync(message, cancellationToken);
                break;
        }

        route.Status = (int)DiagnosisSessionStatus.Failed;
        route.ModifyTime = DateTime.UtcNow;
        await routeRepo.UpdateAsync(route, cancellationToken);
    }

    private async Task ApplyTongueCompletedAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken)
    {
        var entity = await tongueRepo.GetForWriteAsync(message.SessionId, cancellationToken);
        if (entity is null || entity.Status is (int)TongueDiagnosisStatus.Success)
        {
            return;
        }

        ApplyVendorRef(entity, message.VendorRef);
        entity.ReportRawJson = ToReportJson(message.Unified);
        entity.Status = (int)TongueDiagnosisStatus.Success;
        entity.PlatformStatus = message.Status ?? "completed";
        entity.CompletedAt = message.CompletedAt;
        await tongueRepo.UpdateAsync(entity, cancellationToken);
    }

    private async Task ApplyFaceCompletedAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken)
    {
        var entity = await faceRepo.GetForWriteAsync(message.SessionId, cancellationToken);
        if (entity is null || entity.Status is (int)FaceDiagnosisStatus.Success)
        {
            return;
        }

        ApplyVendorRef(entity, message.VendorRef);
        switch (message.Status?.ToLowerInvariant())
        {
            case "completed":
                entity.ReportRawJson = ToReportJson(message.Unified);
                entity.Status = (int)FaceDiagnosisStatus.Success;
                entity.PlatformStatus = "completed";
                entity.CompletedAt = message.CompletedAt;
                break;
            case "questions":
                entity.PlatformStatus = "questions";
                await faceRepo.ReplaceSubjectsAsync(message.SessionId, MapFaceSubjects(message), cancellationToken);
                break;
            default:
                entity.ReportRawJson = ToReportJson(message.Unified);
                entity.Status = (int)FaceDiagnosisStatus.Success;
                entity.PlatformStatus = message.Status ?? "completed";
                entity.CompletedAt = message.CompletedAt;
                break;
        }

        await faceRepo.UpdateAsync(entity, cancellationToken);
    }

    private async Task ApplyPulseCompletedAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken)
    {
        var entity = await pulseRepo.GetForWriteAsync(message.SessionId, cancellationToken);
        if (entity is null || entity.Status is (int)PulseDiagnosisStatus.Success)
        {
            return;
        }

        ApplyVendorRef(entity, message.VendorRef);
        entity.ReportRawJson = ToReportJson(message.Unified);
        entity.Status = (int)PulseDiagnosisStatus.Success;
        entity.PlatformStatus = message.Status ?? "completed";
        entity.CompletedAt = message.CompletedAt;
        await pulseRepo.UpdateAsync(entity, cancellationToken);
    }

    private async Task ApplyTongueFailedAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken)
    {
        var entity = await tongueRepo.GetForWriteAsync(message.SessionId, cancellationToken);
        if (entity is null || entity.Status is (int)TongueDiagnosisStatus.Success)
        {
            return;
        }

        entity.Status = (int)TongueDiagnosisStatus.Failed;
        entity.FailReason = message.ErrorMessage;
        entity.PlatformStatus = "failed";
        await tongueRepo.UpdateAsync(entity, cancellationToken);
    }

    private async Task ApplyFaceFailedAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken)
    {
        var entity = await faceRepo.GetForWriteAsync(message.SessionId, cancellationToken);
        if (entity is null || entity.Status is (int)FaceDiagnosisStatus.Success)
        {
            return;
        }

        entity.Status = (int)FaceDiagnosisStatus.Failed;
        entity.FailReason = message.ErrorMessage;
        entity.PlatformStatus = "failed";
        await faceRepo.UpdateAsync(entity, cancellationToken);
    }

    private async Task ApplyPulseFailedAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken)
    {
        var entity = await pulseRepo.GetForWriteAsync(message.SessionId, cancellationToken);
        if (entity is null || entity.Status is (int)PulseDiagnosisStatus.Success)
        {
            return;
        }

        entity.Status = (int)PulseDiagnosisStatus.Failed;
        entity.FailReason = message.ErrorMessage;
        entity.PlatformStatus = "failed";
        await pulseRepo.UpdateAsync(entity, cancellationToken);
    }

    private static string? ToReportJson(JsonElement? unified) =>
        unified is { ValueKind: not JsonValueKind.Null and not JsonValueKind.Undefined } element
            ? element.GetRawText()
            : null;

    private static void ApplyVendorRef(TongueDiagnosis entity, string? vendorRef)
    {
        if (!string.IsNullOrWhiteSpace(vendorRef))
        {
            entity.PlatformId = vendorRef;
        }
    }

    private static void ApplyVendorRef(FaceDiagnosis entity, string? vendorRef)
    {
        if (!string.IsNullOrWhiteSpace(vendorRef))
        {
            entity.PlatformId = vendorRef;
        }
    }

    private static void ApplyVendorRef(PulseDiagnosis entity, string? vendorRef)
    {
        if (!string.IsNullOrWhiteSpace(vendorRef))
        {
            entity.PlatformId = vendorRef;
        }
    }

    private static List<FaceDiagnosisSubject> MapFaceSubjects(DeviceAnalyzeCompletedMessage message)
    {
        var list = new List<FaceDiagnosisSubject>();
        var order = 0;
        foreach (var q in message.Questions)
        {
            list.Add(new FaceDiagnosisSubject
            {
                Id = IdGenerater.GetNextId(),
                FaceId = message.SessionId,
                SortOrder = order++,
                SubjectId = q.SubjectId,
                SubjectTitle = q.Title,
                SubjectType = 1,
            });
        }

        return list;
    }

    private static int MapRouteStatus(string? status) => status?.ToLowerInvariant() switch
    {
        "completed" => (int)DiagnosisSessionStatus.Completed,
        "questions" or "pending" => (int)DiagnosisSessionStatus.Waiting,
        _ => (int)DiagnosisSessionStatus.Completed,
    };
}
