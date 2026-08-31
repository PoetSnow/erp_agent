using System.Text.Json;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Adapters;

public interface IDiagnosisAdapter
{
    string Algorithm { get; }

    bool CanHandle(string algorithm);

    UnifiedHealthResponse Adapt(JsonElement payload, string modality, bool includeRaw);
}
