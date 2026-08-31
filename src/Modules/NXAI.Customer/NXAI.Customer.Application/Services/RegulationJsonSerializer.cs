using System.Text.Json;
using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Services;

internal static class RegulationJsonSerializer
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
        };
        // presetJson 内嵌雪花 Id 常为字符串，必须能读成 long?/long
        options.Converters.Add(new Int64JsonConverter());
        options.Converters.Add(new Int64NullableJsonConverter());
        return options;
    }

    public static string SerializeCapability(RegulationCapabilityConfigDto dto) =>
        JsonSerializer.Serialize(dto, Options);

    public static RegulationCapabilityConfigDto DeserializeCapability(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "{}")
        {
            return new RegulationCapabilityConfigDto();
        }

        return JsonSerializer.Deserialize<RegulationCapabilityConfigDto>(json, Options)
               ?? new RegulationCapabilityConfigDto();
    }

    public static string SerializeLlm(RegulationLlmConfigDto? dto) =>
        dto is null ? "{}" : JsonSerializer.Serialize(dto, Options);

    public static RegulationLlmConfigDto? DeserializeLlm(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "{}")
        {
            return null;
        }

        return JsonSerializer.Deserialize<RegulationLlmConfigDto>(json, Options);
    }

    public static string SerializeConditions(IEnumerable<RegulationMatchConditionDto> conditions) =>
        JsonSerializer.Serialize(conditions, Options);

    public static List<RegulationMatchConditionDto> DeserializeConditions(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<RegulationMatchConditionDto>>(json, Options) ?? [];
    }

    public static string SerializeOutputBinding(RegulationRuleOutputCreationDto dto) =>
        SerializeOutputPreset(dto.DimensionCode, dto.MatchValue, dto.DimensionItemId, dto.PresetJson);

    public static string SerializeOutputBinding(RegulationRuleOutputBundleSaveDto dto) =>
        SerializeOutputPreset(dto.DimensionCode, dto.MatchValue, dto.DimensionItemId, dto.PresetJson);

    public static string SerializeOutputPreset(
        string dimensionCode,
        string matchValue,
        long? dimensionItemId,
        string? presetJson = null)
    {
        var preset = DeserializeOutputPreset(presetJson);
        if (!string.IsNullOrWhiteSpace(dimensionCode))
        {
            preset.DimensionCode = dimensionCode;
        }

        if (!string.IsNullOrWhiteSpace(matchValue))
        {
            preset.MatchValue = matchValue;
        }

        if (dimensionItemId.HasValue)
        {
            preset.DimensionItemId = dimensionItemId;
        }

        NormalizeOutputPreset(preset);
        return JsonSerializer.Serialize(preset, Options);
    }

    public static RegulationOutputPresetDto DeserializeOutputPreset(string? presetJson)
    {
        if (string.IsNullOrWhiteSpace(presetJson) || presetJson == "{}")
        {
            return new RegulationOutputPresetDto();
        }

        try
        {
            return JsonSerializer.Deserialize<RegulationOutputPresetDto>(presetJson, Options)
                   ?? new RegulationOutputPresetDto();
        }
        catch (JsonException)
        {
            var legacy = DeserializeOutputBinding(presetJson);
            return legacy is null
                ? new RegulationOutputPresetDto()
                : new RegulationOutputPresetDto
                {
                    DimensionCode = legacy.DimensionCode,
                    MatchValue = legacy.MatchValue,
                    DimensionItemId = legacy.DimensionItemId,
                };
        }
    }

    public static void NormalizeOutputPreset(RegulationOutputPresetDto preset)
    {
        preset.ProductPool ??= [];
        preset.PickPolicy ??= new RegulationPickPolicyDto();
        if (preset.PickPolicy.PickCount <= 0)
        {
            preset.PickPolicy.PickCount = 1;
        }

        if (string.IsNullOrWhiteSpace(preset.PickPolicy.Mode))
        {
            preset.PickPolicy.Mode = "random";
        }

        foreach (var item in preset.ProductPool)
        {
            if (string.IsNullOrWhiteSpace(item.Id))
            {
                item.Id = Guid.NewGuid().ToString("N");
            }

            if (item.Weight <= 0)
            {
                item.Weight = 1;
            }
        }
    }

    [Obsolete("Use SerializeOutputPreset")]
    public static string SerializeOutputBindingLegacy(
        string dimensionCode,
        string matchValue,
        long? dimensionItemId,
        string? presetJson = null) =>
        SerializeOutputPreset(dimensionCode, matchValue, dimensionItemId, presetJson);

    public static RegulationOutputBindingDto? DeserializeOutputBinding(string presetJson)
    {
        if (string.IsNullOrWhiteSpace(presetJson) || presetJson == "{}")
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<RegulationOutputBindingDto>(presetJson, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static void ApplyOutputBinding(RegulationRuleOutputCreationDto dto)
    {
        var preset = DeserializeOutputPreset(dto.PresetJson);
        if (string.IsNullOrWhiteSpace(preset.DimensionCode) && string.IsNullOrWhiteSpace(preset.MatchValue))
        {
            return;
        }

        dto.DimensionCode = preset.DimensionCode;
        dto.MatchValue = preset.MatchValue;
        dto.DimensionItemId = preset.DimensionItemId;
    }

    public static string SerializeEntitlementSpec(RegulationEntitlementSpecDto dto) =>
        JsonSerializer.Serialize(dto, Options);

    public static RegulationEntitlementSpecDto DeserializeEntitlementSpec(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "{}")
        {
            return new RegulationEntitlementSpecDto();
        }

        try
        {
            return JsonSerializer.Deserialize<RegulationEntitlementSpecDto>(json, Options)
                   ?? new RegulationEntitlementSpecDto();
        }
        catch (JsonException)
        {
            return new RegulationEntitlementSpecDto();
        }
    }
}

internal sealed class RegulationOutputBindingDto
{
    public string DimensionCode { get; set; } = string.Empty;
    public string MatchValue { get; set; } = string.Empty;
    public long? DimensionItemId { get; set; }
}
