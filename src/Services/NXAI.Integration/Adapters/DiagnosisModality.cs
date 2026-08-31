using NXAI.Integration.Application.Adapters;

namespace NXAI.Integration.Application.Adapters;

/// <summary>诊断类型：面诊 / 舌诊 / 脉诊</summary>
public static class DiagnosisModality
{
    public const string Face = "face";
    public const string Tongue = "tongue";
    public const string Pulse = "pulse";

    public static string Normalize(string? modality)
    {
        if (string.IsNullOrWhiteSpace(modality))
        {
            return Tongue;
        }

        var m = modality.Trim().ToLowerInvariant();
        return m switch
        {
            "face" or "面诊" or "face_diagnosis" => Face,
            "tongue" or "舌诊" or "tongue_diagnosis" => Tongue,
            "pulse" or "脉诊" or "pulse_diagnosis" => Pulse,
            _ => throw new ArgumentException($"不支持的 modality: {modality}，请使用 face / tongue / pulse。")
        };
    }

    public static bool IsFace(string modality) =>
        string.Equals(modality, Face, StringComparison.OrdinalIgnoreCase);

    public static bool IsPulse(string modality) =>
        string.Equals(modality, Pulse, StringComparison.OrdinalIgnoreCase);
}
