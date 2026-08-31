using NXAI.Devices.Application.Contracts.Integration;

namespace NXAI.Devices.Application.Contracts.Integration;

/// <summary>
/// 诊测分析网关投递结果（CAP 异步 vs HTTP 同步）。
/// </summary>
public sealed class DiagnosisAnalyzeGatewayResult
{
    public bool IsDeferred { get; init; }

    public DeviceAnalyzeCompletedMessage? Completed { get; init; }

    public DeviceAnalyzeFailedMessage? Failed { get; init; }

    public static DiagnosisAnalyzeGatewayResult Deferred() => new() { IsDeferred = true };

    public static DiagnosisAnalyzeGatewayResult FromCompleted(DeviceAnalyzeCompletedMessage message) =>
        new() { IsDeferred = false, Completed = message };

    public static DiagnosisAnalyzeGatewayResult FromFailed(DeviceAnalyzeFailedMessage message) =>
        new() { IsDeferred = false, Failed = message };
}
