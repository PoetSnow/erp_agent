using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Vendors.Ppg;

/// <summary>
/// libppg 输出 → UnifiedHealthResponse。
/// </summary>
public static class PpgPulseUnifiedMapper
{
    public static UnifiedHealthResponse Map(
        OutputInfoView output,
        IReadOnlyList<PulseRuleItem> rules,
        long sessionId,
        bool includeRaw = true)
    {
        var mainConclusion = rules.Count > 0
            ? string.Join("、", rules.Select(r => r.Code))
            : NormalizeLines(output.s_res);

        var unified = new UnifiedHealthResponse
        {
            Meta = new UnifiedMeta
            {
                RecordId = sessionId.ToString(),
                Type = "pulse",
                Algorithm = "PPG",
                Success = true,
                CreateTime = DateTime.UtcNow.ToString("O"),
            },
            Summary = new UnifiedSummary
            {
                Result = "completed",
                MainConclusion = mainConclusion,
                Keywords = rules.Select(r => r.Name).Distinct().ToList(),
            },
            Features = rules.Select(r => new UnifiedFeatureItem
            {
                Category = "pulse",
                Name = r.Name,
                Code = r.Code,
                Description = r.Description,
                Status = r.Grade?.ToString() ?? string.Empty,
            }).ToList(),
            Diagnosis = rules
                .Where(r => !string.IsNullOrWhiteSpace(r.Description))
                .Select(r => new UnifiedDiagnosisItem
                {
                    Type = "pulse",
                    Name = r.Name,
                    Description = r.Description,
                    Evidence = [r.Code],
                })
                .ToList(),
            Modules = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["pulseRules"] = rules,
                ["metrics"] = BuildMetrics(output),
            },
        };

        if (includeRaw)
        {
            unified.Raw = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["s_res"] = output.s_res,
                ["maixiang_res"] = output.maixiang_res,
            };
        }

        return unified;
    }

    private static string? NormalizeLines(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Aggregate((a, b) => $"{a}、{b}");
    }

    private static Dictionary<string, object?> BuildMetrics(OutputInfoView output) =>
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["S_1"] = output.S_1,
            ["S_2"] = output.S_2,
            ["T_1"] = output.T_1,
            ["T_2"] = output.T_2,
            ["H_1"] = output.H_1,
            ["H_2"] = output.H_2,
            ["t_1"] = output.t_1,
            ["t_2"] = output.t_2,
            ["xielv_1"] = output.xielv_1,
            ["xielv_2"] = output.xielv_2,
            ["jiajiao_1"] = output.jiajiao_1,
            ["jiajiao_2"] = output.jiajiao_2,
            ["xiangdui_1"] = output.xiangdui_1,
            ["xiangdui_2"] = output.xiangdui_2,
            ["data_len"] = output.data_len,
        };
}
