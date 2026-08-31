using System.Text.Json;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Adapters;

public sealed class DiagnosisNormalizationService(IEnumerable<IDiagnosisAdapter> adapters)
{
    public UnifiedHealthResponse NormalizeAlgorithmJson(
        JsonElement algorithmRoot,
        string modality,
        string? algorithm = null,
        bool includeRaw = false)
    {
        algorithm ??= AlgorithmJsonDetector.InferAlgorithm(algorithmRoot);
        var adapter = adapters.FirstOrDefault(a => a.CanHandle(algorithm))
            ?? throw new NotSupportedException($"??????: {algorithm}");

        var normalizedModality = DiagnosisModality.Normalize(modality);
        if (algorithmRoot.ValueKind is JsonValueKind.Undefined)
        {
            throw new ArgumentException("????????");
        }

        var payload = JsonDocument.Parse(algorithmRoot.GetRawText()).RootElement.Clone();
        return adapter.Adapt(payload, normalizedModality, includeRaw);
    }
}
