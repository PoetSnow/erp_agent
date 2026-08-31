using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// AI 大脑 Config API 客户端（Infrastructure 实现）。
/// </summary>
public interface IBrainRegulationConfigClient
{
    Task<(bool Success, string? Error)> PushRegulationSnapshotAsync(
        string brainBaseUrl,
        RegulationSnapshotPayloadDto payload,
        CancellationToken cancellationToken = default);

    Task<(bool Success, string? Error)> PushLlmProfileAsync(
        LlmProfileBrainPushDto payload,
        CancellationToken cancellationToken = default);

    string ComputeChecksum(RegulationSnapshotPayloadDto payload);
}
