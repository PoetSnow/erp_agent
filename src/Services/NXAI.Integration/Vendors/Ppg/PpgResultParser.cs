using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace NXAI.Integration.Application.Vendors.Ppg;

/// <summary>
/// 把 DLL 的 s_res / maixiang_res（\n 分割）解析成脉象规则数据。
/// </summary>
public static class PpgResultParser
{
    private static readonly Regex CodeGrade = new(@"^(?<name>\p{IsCJKUnifiedIdeographs}+)(?<grade>\d+)$", RegexOptions.Compiled);

    public static List<PulseRuleItem> Parse(string? sRes, string? maiXiangRes)
    {
        var codes = SplitLines(sRes);
        var texts = SplitLines(maiXiangRes);
        var rules = new List<PulseRuleItem>(codes.Count);

        for (var i = 0; i < codes.Count; i++)
        {
            var raw = codes[i];
            var m = CodeGrade.Match(raw);
            var name = m.Success ? m.Groups["name"].Value : raw;
            var grade = m.Success && int.TryParse(m.Groups["grade"].Value, out var g) ? g : (int?)null;
            var desc = i < texts.Count ? texts[i] : FindDescription(name, texts);

            rules.Add(new PulseRuleItem
            {
                Code = raw,
                Name = name,
                Grade = grade,
                Description = desc ?? string.Empty,
            });
        }

        return rules;
    }

    public static string ToRuleJson(IReadOnlyList<PulseRuleItem> rules, bool writeIndented = true) =>
        JsonSerializer.Serialize(rules, new JsonSerializerOptions
        {
            WriteIndented = writeIndented,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        });

    public static string ToRuleTsv(IReadOnlyList<PulseRuleItem> rules)
    {
        var sb = new StringBuilder();
        foreach (var r in rules)
        {
            var desc = r.Description.Replace("\r", " ").Replace("\n", " ").Trim();
            sb.Append(r.Name).Append('\t')
                .Append(r.Grade?.ToString() ?? "").Append('\t')
                .Append(desc).AppendLine();
        }

        return sb.ToString();
    }

    private static List<string> SplitLines(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        return text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => x.Length > 0)
            .ToList();
    }

    private static string? FindDescription(string name, IReadOnlyList<string> texts)
    {
        foreach (var t in texts)
        {
            if (t.StartsWith(name + "脉", StringComparison.Ordinal) ||
                t.StartsWith(name, StringComparison.Ordinal))
            {
                return t;
            }
        }

        return null;
    }
}

public sealed class PulseRuleItem
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int? Grade { get; init; }
    public string Description { get; init; } = string.Empty;
}
