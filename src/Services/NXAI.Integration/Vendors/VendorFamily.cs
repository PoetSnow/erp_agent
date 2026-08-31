namespace NXAI.Integration.Application.Vendors;

/// <summary>
/// 厂商族：由 <c>md_algorithm_provider.code</c> 前缀决定（如 XA-Tongue → XA）。
/// 同族共用一套签名/传输；后缀仅区分模态。
/// </summary>
public static class VendorFamily
{
    public const string Xa = "XA";
    public const string Al = "AL";
    public const string Pf = "PF";

    public const string ModalityTongue = "Tongue";
    public const string ModalityFace = "Face";
    public const string ModalityPulse = "Pulse";

    /// <summary>解析 ProviderCode → (族, 模态后缀)。形如 Family-Modality 即成功（族不写死）。</summary>
    public static bool TryParse(string? providerCode, out string family, out string modality)
    {
        family = string.Empty;
        modality = string.Empty;
        if (string.IsNullOrWhiteSpace(providerCode))
        {
            return false;
        }

        var code = providerCode.Trim();
        var dash = code.IndexOf('-');
        if (dash <= 0 || dash >= code.Length - 1)
        {
            return false;
        }

        family = code[..dash].Trim().ToUpperInvariant();
        modality = code[(dash + 1)..].Trim();
        return family.Length > 0 && modality.Length > 0;
    }

    public static bool IsXa(string? providerCode) =>
        TryParse(providerCode, out var f, out _) && f == Xa;

    public static bool IsAl(string? providerCode) =>
        TryParse(providerCode, out var f, out _) && f == Al;

    public static bool IsPf(string? providerCode) =>
        TryParse(providerCode, out var f, out _) && f == Pf;

    public static bool IsTongue(string? providerCode) =>
        TryParse(providerCode, out _, out var m)
        && m.Equals(ModalityTongue, StringComparison.OrdinalIgnoreCase);

    public static bool IsFace(string? providerCode) =>
        TryParse(providerCode, out _, out var m)
        && m.Equals(ModalityFace, StringComparison.OrdinalIgnoreCase);

    public static bool IsPulse(string? providerCode) =>
        TryParse(providerCode, out _, out var m)
        && m.Equals(ModalityPulse, StringComparison.OrdinalIgnoreCase);

    /// <summary>舌诊 HTTP：*-Tongue，且非本地脉诊族 PF（具体厂商由已注册 Handler 决定）。</summary>
    public static bool IsTongueHttp(string? providerCode) =>
        TryParse(providerCode, out var f, out var m)
        && !f.Equals(Pf, StringComparison.OrdinalIgnoreCase)
        && m.Equals(ModalityTongue, StringComparison.OrdinalIgnoreCase);

    /// <summary>面诊 HTTP：*-Face，且非 PF。</summary>
    public static bool IsFaceHttp(string? providerCode) =>
        TryParse(providerCode, out var f, out var m)
        && !f.Equals(Pf, StringComparison.OrdinalIgnoreCase)
        && m.Equals(ModalityFace, StringComparison.OrdinalIgnoreCase);

    /// <summary>本地脉诊：PF + Pulse。</summary>
    public static bool IsPfPulse(string? providerCode) =>
        TryParse(providerCode, out var f, out var m)
        && f == Pf
        && m.Equals(ModalityPulse, StringComparison.OrdinalIgnoreCase);
}
