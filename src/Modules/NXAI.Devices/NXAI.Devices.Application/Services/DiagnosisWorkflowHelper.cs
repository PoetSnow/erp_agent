using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Repositories;

namespace NXAI.Devices.Application.Services;

internal static class DiagnosisWorkflowHelper
{
    internal static async Task InsertRouteAsync(
        IDiagnosisRouteRepository routeRepo,
        long id,
        string modality,
        long deviceId,
        string algorithm,
        int status,
        CancellationToken cancellationToken)
    {
        await routeRepo.InsertAsync(new DiagnosisRoute
        {
            Id = id,
            NewId = id,
            Modality = modality,
            Storage = 1,
            DeviceId = deviceId,
            Algorithm = algorithm,
            Status = status,
            CreateTime = DateTime.UtcNow,
            ModifyTime = DateTime.UtcNow
        }, cancellationToken);
    }

    internal static async Task<(bool Success, string? ErrorMessage)> ApplyGatewayResultAsync(
        DiagnosisAnalyzeGatewayResult gatewayResult,
        IDiagnosisAnalyzeResultApplier resultApplier,
        CancellationToken cancellationToken)
    {
        if (gatewayResult.IsDeferred)
        {
            return (true, null);
        }

        if (gatewayResult.Failed is not null)
        {
            await resultApplier.ApplyFailedAsync(gatewayResult.Failed, cancellationToken);
            return (false, gatewayResult.Failed.ErrorMessage);
        }

        if (gatewayResult.Completed is not null)
        {
            await resultApplier.ApplyCompletedAsync(gatewayResult.Completed, cancellationToken);
            return (true, null);
        }

        return (false, "诊测网关返回空结果");
    }
}
