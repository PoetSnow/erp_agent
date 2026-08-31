using System.Text.Json;
using System.Text.RegularExpressions;
using NXAI.Integration.Application.Adapters.Common;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Adapters;

internal static partial class DiagnosisMappingHelper
{
    public static string NormalizeStatus(string? situationOrResult)
    {
        if (string.IsNullOrWhiteSpace(situationOrResult))
        {
            return "unknown";
        }

        var s = situationOrResult.Trim();
        if (s.Contains("??", StringComparison.Ordinal) || s.Contains("???", StringComparison.Ordinal))
        {
            return "abnormal";
        }

        if (s.Contains("??", StringComparison.Ordinal) || s.Equals("normal", StringComparison.OrdinalIgnoreCase))
        {
            return "normal";
        }

        return "unknown";
    }

    /// <summary>???/?????? A ? feature_category</summary>
    public static bool MatchesModalityCategory(string? featureCategory, string modality)
    {
        if (string.IsNullOrWhiteSpace(featureCategory))
        {
            return true;
        }

        var cat = featureCategory.Trim();
        if (DiagnosisModality.IsFace(modality))
        {
            return cat.Contains('?', StringComparison.Ordinal)
                || cat.Contains("?", StringComparison.Ordinal)
                || cat.Contains("?", StringComparison.Ordinal)
                || cat.Contains("?", StringComparison.Ordinal);
        }

        return cat.Contains('?', StringComparison.Ordinal);
    }

    /// <summary>??? A features ?? modality?????? ? face??? ? tongue?</summary>
    public static string? InferModalityFromMacrocuraFeatures(IEnumerable<string?> categories)
    {
        var list = categories.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c!.Trim()).ToList();
        if (list.Count == 0)
        {
            return null;
        }

        var faceCount = list.Count(c => c.Contains('?', StringComparison.Ordinal) || c.Contains("?", StringComparison.Ordinal));
        var tongueCount = list.Count(c => c.Contains('?', StringComparison.Ordinal));
        if (faceCount > tongueCount)
        {
            return DiagnosisModality.Face;
        }

        if (tongueCount > faceCount)
        {
            return DiagnosisModality.Tongue;
        }

        return null;
    }

    public static string ToFeatureCode(string? category, string? group, string? name)
    {
        var raw = $"{category}_{group}_{name}";
        var slug = NonWordRegex().Replace(raw, "_").Trim('_').ToLowerInvariant();
        return string.IsNullOrEmpty(slug) ? "feature_unknown" : slug;
    }

    public static string ToConstitutionCode(string name)
    {
        var slug = NonWordRegex().Replace(name, "_").Trim('_').ToLowerInvariant();
        return string.IsNullOrEmpty(slug) ? "constitution_unknown" : slug;
    }

    public static List<string> SplitNames(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        return text.Split(['?', '?', ',', ';', '?'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }

    public static void AddAdvice(
        UnifiedAdviceCollection advices,
        string bucket,
        string? title,
        string? content,
        string? kind = null)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        var entry = new UnifiedAdviceEntry { Title = title, Content = content, Kind = kind };
        var list = bucket switch
        {
            "diet" => advices.Diet,
            "exercise" => advices.Exercise,
            "sleep" => advices.Sleep,
            "emotion" => advices.Emotion,
            "medicine" => advices.Medicine,
            "acupoint" => advices.Acupoint,
            "musicTherapy" => advices.MusicTherapy,
            "moxibustion" => advices.Moxibustion,
            _ => advices.Other
        };
        list.Add(entry);
    }

    public static void MapMacrocuraAdviceBucket(UnifiedAdviceCollection advices, string bucketKey, List<ApiAdviceItem>? items)
    {
        if (items is null)
        {
            return;
        }

        foreach (var item in items)
        {
            var target = ClassifyMacrocuraAdviceBucket(bucketKey, item.Title);
            AddAdvice(advices, target, item.Title, item.Advice);
        }
    }

    private static string ClassifyMacrocuraAdviceBucket(string bucketKey, string? title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            if (title.Contains("??", StringComparison.Ordinal) || title.Contains("?", StringComparison.Ordinal))
            {
                return "moxibustion";
            }

            if (title.Contains("?", StringComparison.Ordinal) || title.Contains("??", StringComparison.Ordinal) || title.Contains("??", StringComparison.Ordinal))
            {
                return "acupoint";
            }

            if (title.Contains("??", StringComparison.Ordinal))
            {
                return "emotion";
            }
        }

        return bucketKey switch
        {
            "food" => "diet",
            "sport" => "exercise",
            "music" => "musicTherapy",
            "sleep" => "sleep",
            "treatment" => "other",
            _ => "other"
        };
    }

    public static JsonElement? GetProperty(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var prop))
            {
                return prop;
            }
        }

        return null;
    }

    public static string? GetString(JsonElement element, params string[] names)
    {
        var prop = GetProperty(element, names);
        if (prop is null)
        {
            return null;
        }

        return prop.Value.ValueKind switch
        {
            JsonValueKind.String => prop.Value.GetString(),
            JsonValueKind.Number => prop.Value.GetRawText(),
            _ => null
        };
    }

    public static double? GetDouble(JsonElement element, params string[] names)
    {
        var prop = GetProperty(element, names);
        if (prop is null)
        {
            return null;
        }

        if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetDouble(out var d))
        {
            return d;
        }

        if (prop.Value.ValueKind == JsonValueKind.String && double.TryParse(prop.Value.GetString(), out var parsed))
        {
            return parsed;
        }

        return null;
    }

    public static object? JsonElementToObject(JsonElement element) =>
        element.ValueKind switch
        {
            JsonValueKind.Object => element.EnumerateObject()
                .ToDictionary(p => p.Name, p => JsonElementToObject(p.Value), StringComparer.OrdinalIgnoreCase),
            JsonValueKind.Array => element.EnumerateArray().Select(JsonElementToObject).ToList(),
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };

    [GeneratedRegex(@"[^\w\u4e00-\u9fa5]+", RegexOptions.Compiled)]
    private static partial Regex NonWordRegex();
}
