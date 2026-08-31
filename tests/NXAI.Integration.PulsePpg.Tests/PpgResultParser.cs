using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace NXAI.Integration.PulsePpg.Tests;

/// <summary>
/// 把 DLL 的 s_res / maixiang_res（\n 分割）解析成脉象规则数据。
/// </summary>
public static class PpgResultParser
{
    private static readonly Regex CodeGrade = new(@"^(?<name>\p{IsCJKUnifiedIdeographs}+)(?<grade>\d+)$", RegexOptions.Compiled);

    /// <summary>
    /// s_res 例：浮3\n细3\n迟1\n
    /// maixiang_res 例：按同样顺序 \n 分割的说明段落
    /// </summary>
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

            // 优先按下标对齐；对不上再按「{脉名}脉」/脉名 开头匹配说明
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

    /// <summary>纯文本：脉象\t等级\t说明（说明内换行压成空格）</summary>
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

/// <summary>单条脉象规则（可供后续调理匹配使用）。</summary>
public sealed class PulseRuleItem
{
    /// <summary>原始码，如 浮3</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>脉象名，如 浮</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>强度等级，如 3</summary>
    public int? Grade { get; init; }

    /// <summary>对应说明（maixiang_res 中同序段落）</summary>
    public string Description { get; init; } = string.Empty;
}
