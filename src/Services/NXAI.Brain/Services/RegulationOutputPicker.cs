using System.Text.Json;
using NXAI.Brain.Application.Contracts;

namespace NXAI.Brain.Application.Services;

internal static class RegulationOutputPicker
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public static List<RegulationSnapshotRuleOutputDto> ExpandPickedOutputs(
        IEnumerable<RegulationSnapshotRuleOutputDto> matched,
        long? deviceId)
    {
        var result = new List<RegulationSnapshotRuleOutputDto>();
        foreach (var output in matched)
        {
            if (output.ItemType != 1)
            {
                result.Add(output);
                continue;
            }

            var preset = ParsePreset(output.PresetJson);
            if (preset.ProductPool.Count == 0)
            {
                result.Add(output);
                continue;
            }

            var picked = PickItems(preset.ProductPool, preset.PickPolicy, deviceId, output.Id);
            foreach (var item in picked)
            {
                result.Add(new RegulationSnapshotRuleOutputDto
                {
                    Id = output.Id,
                    ItemType = output.ItemType,
                    Title = item.Title,
                    Content = item.Content,
                    PresetJson = output.PresetJson,
                    RelatedMaterialId = item.RelatedMaterialId ?? output.RelatedMaterialId,
                    DimensionCode = output.DimensionCode,
                    MatchValue = output.MatchValue,
                    DimensionItemId = output.DimensionItemId,
                    SortNo = output.SortNo,
                });
            }
        }

        return result;
    }

    private static List<ProductPoolItem> PickItems(
        List<ProductPoolItem> pool,
        PickPolicy policy,
        long? deviceId,
        long outputId)
    {
        if (pool.Count == 0)
        {
            return [];
        }

        var pickCount = policy.PickCount <= 0 ? 1 : Math.Min(policy.PickCount, pool.Count);
        var mode = (policy.Mode ?? "random").Trim().ToLowerInvariant();

        return mode switch
        {
            "weighted" => PickWeighted(pool, pickCount),
            "rotate" => PickRotate(pool, pickCount, deviceId, outputId),
            _ => PickRandom(pool, pickCount, deviceId, outputId),
        };
    }

    private static List<ProductPoolItem> PickRandom(List<ProductPoolItem> pool, int pickCount, long? deviceId, long outputId)
    {
        var seed = HashCode.Combine(deviceId ?? 0, outputId, DateTime.UtcNow.Date.Ticks);
        var rng = new Random(seed);
        return pool.OrderBy(_ => rng.Next()).Take(pickCount).ToList();
    }

    private static List<ProductPoolItem> PickWeighted(List<ProductPoolItem> pool, int pickCount)
    {
        var result = new List<ProductPoolItem>();
        var remaining = pool.ToList();
        while (result.Count < pickCount && remaining.Count > 0)
        {
            var total = remaining.Sum(x => Math.Max(1, x.Weight));
            var roll = Random.Shared.Next(total);
            var acc = 0;
            ProductPoolItem? chosen = null;
            foreach (var item in remaining)
            {
                acc += Math.Max(1, item.Weight);
                if (roll < acc)
                {
                    chosen = item;
                    break;
                }
            }

            chosen ??= remaining[0];
            result.Add(chosen);
            remaining.Remove(chosen);
        }

        return result;
    }

    private static List<ProductPoolItem> PickRotate(List<ProductPoolItem> pool, int pickCount, long? deviceId, long outputId)
    {
        var start = Math.Abs(HashCode.Combine(deviceId ?? 0, outputId, DateTime.UtcNow.Date.Ticks)) % pool.Count;
        var result = new List<ProductPoolItem>();
        for (var i = 0; i < pickCount; i++)
        {
            result.Add(pool[(start + i) % pool.Count]);
        }

        return result;
    }

    private static OutputPreset ParsePreset(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "{}")
        {
            return new OutputPreset();
        }

        try
        {
            return JsonSerializer.Deserialize<OutputPreset>(json, JsonOptions) ?? new OutputPreset();
        }
        catch (JsonException)
        {
            return new OutputPreset();
        }
    }

    private sealed class OutputPreset
    {
        public List<ProductPoolItem> ProductPool { get; set; } = [];
        public PickPolicy PickPolicy { get; set; } = new();
    }

    private sealed class ProductPoolItem
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public long? RelatedMaterialId { get; set; }
        public int Weight { get; set; } = 1;
    }

    private sealed class PickPolicy
    {
        public string Mode { get; set; } = "random";
        public int PickCount { get; set; } = 1;
    }
}
