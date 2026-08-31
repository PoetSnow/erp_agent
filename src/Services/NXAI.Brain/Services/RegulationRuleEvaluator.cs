namespace NXAI.Brain.Application.Services;

using NXAI.Brain.Application.Constants;
using NXAI.Brain.Application.Contracts;

internal static class RegulationRuleEvaluator
{
    public static bool IsCapabilitySatisfied(RegulationCapabilityConfigDto capability, DiagnosisFactBagDto facts)
    {
        if (capability.Modalities.Count == 0)
        {
            return facts.CompletedModalities.Count > 0;
        }

        var completed = facts.CompletedModalities
            .Select(x => x.ToLowerInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return capability.CombinationMode switch
        {
            1 => completed.Count == 1 && capability.Modalities.Any(completed.Contains),
            3 => capability.RequiredModalities.Count > 0
                ? capability.RequiredModalities.All(m => completed.Contains(m))
                : capability.Modalities.All(completed.Contains),
            _ => capability.Modalities.Any(completed.Contains),
        };
    }

    public static bool IsRuleMatched(RegulationSnapshotRuleDto rule, DiagnosisFactBagDto facts)
    {
        if (rule.Conditions.Count == 0)
        {
            return false;
        }

        var results = rule.Conditions.Select(c => IsConditionMatched(c, facts)).ToList();
        return rule.MatchMode switch
        {
            2 => results.All(x => x),
            3 => results.FirstOrDefault(x => x),
            _ => results.Any(x => x),
        };
    }

    private static bool IsConditionMatched(RegulationMatchConditionDto condition, DiagnosisFactBagDto facts)
    {
        var actualValues = ResolveActualValues(condition, facts);
        if (actualValues.Count == 0)
        {
            return false;
        }

        var expected = condition.Values
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (expected.Count == 0)
        {
            return false;
        }

        return condition.Operator switch
        {
            2 => actualValues.Any(v => expected.Contains(v)),
            3 => actualValues.Any(v => expected.Any(e => v.Contains(e, StringComparison.OrdinalIgnoreCase))),
            _ => actualValues.Any(v => expected.Contains(v)),
        };
    }

    private static List<string> ResolveActualValues(RegulationMatchConditionDto condition, DiagnosisFactBagDto facts)
    {
        if (string.Equals(condition.DimensionCode, "pulse_pattern", StringComparison.OrdinalIgnoreCase)
            || string.Equals(condition.Modality, "pulse", StringComparison.OrdinalIgnoreCase)
               && facts.PulsePatterns.Count > 0)
        {
            var patterns = facts.PulsePatterns.AsEnumerable();
            patterns = condition.HandScope switch
            {
                2 => patterns.Where(x => string.Equals(x.Hand, "left", StringComparison.OrdinalIgnoreCase)),
                3 => patterns.Where(x => string.Equals(x.Hand, "right", StringComparison.OrdinalIgnoreCase)),
                4 => patterns,
                _ => patterns,
            };

            return patterns.Select(x => x.Code).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        }

        if (facts.Fields.TryGetValue(condition.DimensionCode, out var direct) && direct is not null)
        {
            return ToStringValues(direct);
        }

        var key = string.IsNullOrWhiteSpace(condition.DimensionCode)
            ? condition.Modality
            : $"{condition.Modality}.{condition.DimensionCode}";

        if (facts.Fields.TryGetValue(key, out var nested) && nested is not null)
        {
            return ToStringValues(nested);
        }

        foreach (var field in facts.Fields)
        {
            if (field.Key.EndsWith(condition.DimensionCode, StringComparison.OrdinalIgnoreCase))
            {
                return ToStringValues(field.Value);
            }
        }

        return [];
    }

    private static List<string> ToStringValues(object? value) => value switch
    {
        null => [],
        string s when !string.IsNullOrWhiteSpace(s) => [s],
        IEnumerable<string> list => list.Where(x => !string.IsNullOrWhiteSpace(x)).ToList(),
        System.Collections.IEnumerable enumerable => enumerable.Cast<object?>()
            .Select(x => x?.ToString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!)
            .ToList(),
        _ => [value.ToString() ?? string.Empty],
    };

    public static List<RegulationSnapshotRuleOutputDto> FilterMatchedOutputs(
        IEnumerable<RegulationSnapshotRuleOutputDto> outputs,
        DiagnosisFactBagDto facts)
    {
        var matched = new List<RegulationSnapshotRuleOutputDto>();
        foreach (var output in outputs.OrderBy(x => x.SortNo))
        {
            if (string.IsNullOrWhiteSpace(output.DimensionCode) && string.IsNullOrWhiteSpace(output.MatchValue))
            {
                matched.Add(output);
                continue;
            }

            if (string.IsNullOrWhiteSpace(output.DimensionCode) || string.IsNullOrWhiteSpace(output.MatchValue))
            {
                continue;
            }

            var condition = new RegulationMatchConditionDto
            {
                DimensionCode = output.DimensionCode,
                Operator = 1,
                Values = [output.MatchValue],
            };

            if (IsConditionMatched(condition, facts))
            {
                matched.Add(output);
            }
        }

        return matched;
    }
}
