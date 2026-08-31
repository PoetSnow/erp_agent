using NXAI.Integration.Application.Messages;

namespace NXAI.Integration.Application.Vendors;

/// <summary>
/// 单次厂商调用上下文：全部来自 Device 算法快照，Integration 不写死 Endpoint/凭证。
/// </summary>
public sealed class VendorCallContext
{
    public required string ProviderCode { get; init; }

    public required string Family { get; init; }

    public required string Modality { get; init; }

    public required string Endpoint { get; init; }

    public required string ConfigJson { get; init; }

    public static bool TryCreate(AlgorithmSnapshotDto snapshot, out VendorCallContext context, out string error)
    {
        context = null!;
        error = string.Empty;

        if (!VendorFamily.TryParse(snapshot.ProviderCode, out var family, out var modality))
        {
            error = $"无法识别 providerCode={snapshot.ProviderCode}，期望形如 Family-Modality（如 XA-Tongue）";
            return false;
        }

        context = new VendorCallContext
        {
            ProviderCode = snapshot.ProviderCode.Trim(),
            Family = family,
            Modality = modality,
            Endpoint = snapshot.Endpoint?.Trim() ?? string.Empty,
            ConfigJson = string.IsNullOrWhiteSpace(snapshot.ConfigJson) ? "{}" : snapshot.ConfigJson
        };
        return true;
    }
}
