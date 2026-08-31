using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NXAI.Brain.Application.Contracts;

namespace NXAI.Brain.Application.Services;

internal static class RegulationSnapshotChecksum
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static string BuildIdempotencyKey(string snapshotId, string version) =>
        $"{snapshotId}:{version}";

    public static string Compute(RegulationSnapshotPayloadDto payload)
    {
        var clone = CloneWithoutChecksum(payload);
        var json = JsonSerializer.Serialize(clone, JsonOptions);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return $"sha256:{Convert.ToHexString(hash).ToLowerInvariant()}";
    }

    public static bool Validate(RegulationSnapshotPayloadDto payload)
    {
        if (string.IsNullOrWhiteSpace(payload.Checksum))
        {
            return false;
        }

        var expected = Compute(payload);
        return string.Equals(expected, payload.Checksum, StringComparison.OrdinalIgnoreCase);
    }

    private static RegulationSnapshotPayloadDto CloneWithoutChecksum(RegulationSnapshotPayloadDto payload) =>
        new()
        {
            SchemaVersion = payload.SchemaVersion,
            SnapshotId = payload.SnapshotId,
            Version = payload.Version,
            TenantId = payload.TenantId,
            TenantCode = payload.TenantCode,
            ScopeType = payload.ScopeType,
            LegacyCustomerId = payload.LegacyCustomerId,
            OwnerUserId = payload.OwnerUserId,
            DeviceModelMaterialId = payload.DeviceModelMaterialId,
            Template = payload.Template,
            Items = payload.Items,
            Strategy = payload.Strategy,
            Rules = payload.Rules,
            Dimensions = payload.Dimensions,
            PublishedAt = payload.PublishedAt,
            Checksum = string.Empty,
        };
}
