using System.Text.Json;
using NXAI.Integration.Application.Adapters;
using NXAI.Integration.Application.Adapters.Common;
using NXAI.Integration.Application.Models;
using NXAI.Integration.Application.Adapters.Vendor;

namespace NXAI.Integration.Application.Adapters;

/// <summary>算法 A 响应形态（AL 网关返回）→ 统一模型，按面诊/舌诊分支蒸馏。</summary>
public class MacrocuraAAdapter : IDiagnosisAdapter
{
    private static readonly JsonSerializerOptions DeserializeOptions = new()
    {
        PropertyNameCaseInsensitive = false
    };

    public string Algorithm => "A";

    public bool CanHandle(string algorithm) =>
        string.Equals(algorithm, "A", StringComparison.OrdinalIgnoreCase)
        || string.Equals(algorithm, "macrocura", StringComparison.OrdinalIgnoreCase);

    public UnifiedHealthResponse Adapt(JsonElement payload, string modality, bool includeRaw)
    {
        var vendor = payload.Deserialize<MacrocuraApiResponse>(DeserializeOptions)
            ?? throw new InvalidOperationException("无法解析算法 A 响应 JSON。");

        var data = vendor.Data ?? throw new InvalidOperationException("算法 A 响应缺少 data。");
        var normalizedModality = DiagnosisModality.Normalize(modality);

        var inferred = DiagnosisMappingHelper.InferModalityFromMacrocuraFeatures(
            data.Features?.Select(f => f.FeatureCategory) ?? []);
        if (inferred is not null && inferred != normalizedModality)
        {
            normalizedModality = inferred;
        }

        var unified = BuildBaseMeta(vendor, data, normalizedModality);

        if (DiagnosisModality.IsFace(normalizedModality))
        {
            AdaptFace(unified, data);
        }
        else
        {
            AdaptTongue(unified, data);
        }

        if (includeRaw)
        {
            unified.Raw = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["algorithmA"] = DiagnosisMappingHelper.JsonElementToObject(payload)
            };
        }

        return unified;
    }

    private static UnifiedHealthResponse BuildBaseMeta(MacrocuraApiResponse vendor, MacrocuraDataDto data, string modality)
    {
        var isFace = DiagnosisModality.IsFace(modality);
        return new UnifiedHealthResponse
        {
            Meta = new UnifiedMeta
            {
                RecordId = data.Uuid,
                Type = modality,
                Algorithm = "A",
                AlgorithmVersion = "macrocura-v2",
                Success = vendor.Success && vendor.Code == 20000,
                Code = vendor.Code.ToString(),
                Message = vendor.Msg,
                LogId = vendor.LogId,
                Score = data.Score,
                Images = new UnifiedImages
                {
                    Front = isFace ? data.FfUrl : data.TfUrl,
                    Bottom = isFace ? null : data.TbUrl
                }
            },
            Summary = new UnifiedSummary
            {
                Result = string.IsNullOrWhiteSpace(data.SyndromeName) ? null : data.SyndromeName,
                MainConclusion = data.SyndromeName,
                HealthScore = data.Score,
                Keywords = DiagnosisMappingHelper.SplitNames(data.PhysiqueName),
                RiskLevel = string.IsNullOrWhiteSpace(data.RiskWarning) ? null : "medium"
            },
            Modules =
            {
                ["modality"] = modality,
                ["modalityLabel"] = isFace ? "面诊" : "舌诊"
            }
        };
    }

    private static void AdaptFace(UnifiedHealthResponse unified, MacrocuraDataDto data)
    {
        MapFeatures(unified, data.Features, DiagnosisModality.Face);
        MapConstitution(unified, data);
        MapDiagnosis(unified, data, DiagnosisModality.Face);
        MapAdvices(unified, data.Advices);

        if (!string.IsNullOrWhiteSpace(data.RiskWarning))
        {
            unified.Modules["complexionBaseExplain"] = data.RiskWarning;
        }

        if (data.Features?.Count > 0)
        {
            unified.Modules["faceFeatures"] = data.Features
                .Where(f => DiagnosisMappingHelper.MatchesModalityCategory(f.FeatureCategory, DiagnosisModality.Face))
                .GroupBy(f => f.FeatureGroup ?? "其他")
                .ToDictionary(g => g.Key, g => (object?)g.ToList(), StringComparer.OrdinalIgnoreCase);
        }
    }

    private static void AdaptTongue(UnifiedHealthResponse unified, MacrocuraDataDto data)
    {
        MapFeatures(unified, data.Features, DiagnosisModality.Tongue);
        MapConstitution(unified, data);
        MapDiagnosis(unified, data, DiagnosisModality.Tongue);
        MapAdvices(unified, data.Advices);
        MapDetectionModule(unified, data);

        unified.Modules["tongueSummary"] = new
        {
            typicalSymptom = data.TypicalSymptom,
            syndromeName = data.SyndromeName
        };

        if (data.Features?.Count > 0)
        {
            unified.Modules["tongueFeatures"] = data.Features
                .Where(f => DiagnosisMappingHelper.MatchesModalityCategory(f.FeatureCategory, DiagnosisModality.Tongue))
                .GroupBy(f => f.FeatureGroup ?? "其他")
                .ToDictionary(g => g.Key, g => (object?)g.ToList(), StringComparer.OrdinalIgnoreCase);
        }
    }

    private static void MapFeatures(UnifiedHealthResponse unified, List<ApiFeatureItem>? features, string modality)
    {
        if (features is null)
        {
            return;
        }

        foreach (var f in features.Where(x => DiagnosisMappingHelper.MatchesModalityCategory(x.FeatureCategory, modality)))
        {
            unified.Features.Add(new UnifiedFeatureItem
            {
                Code = DiagnosisMappingHelper.ToFeatureCode(f.FeatureCategory, f.FeatureGroup, f.FeatureName),
                Category = f.FeatureCategory,
                Group = f.FeatureGroup,
                Name = f.FeatureName,
                Status = DiagnosisMappingHelper.NormalizeStatus(f.FeatureSituation),
                Description = f.FeatureInterpret,
                Source = new UnifiedFeatureSource { Algorithm = "A", Field = "features" }
            });
        }
    }

    private static void MapConstitution(UnifiedHealthResponse unified, MacrocuraDataDto data)
    {
        var names = DiagnosisMappingHelper.SplitNames(data.PhysiqueName);
        foreach (var name in names)
        {
            unified.Constitution.Add(new UnifiedConstitutionItem
            {
                Code = DiagnosisMappingHelper.ToConstitutionCode(name),
                Name = name,
                Features = data.PhysiqueAnalysis,
                CommonDiseases = data.TypicalSymptom
            });
        }

        if (names.Count == 0 && !string.IsNullOrWhiteSpace(data.PhysiqueAnalysis))
        {
            unified.Constitution.Add(new UnifiedConstitutionItem
            {
                Name = data.PhysiqueName,
                Features = data.PhysiqueAnalysis,
                CommonDiseases = data.TypicalSymptom
            });
        }
    }

    private static void MapDiagnosis(UnifiedHealthResponse unified, MacrocuraDataDto data, string modality)
    {
        var evidence = data.Features?
            .Where(x => DiagnosisMappingHelper.MatchesModalityCategory(x.FeatureCategory, modality))
            .Where(x => DiagnosisMappingHelper.NormalizeStatus(x.FeatureSituation) == "abnormal")
            .Select(x => x.FeatureName)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Cast<string>()
            .ToList() ?? [];

        if (!string.IsNullOrWhiteSpace(data.SyndromeName) || !string.IsNullOrWhiteSpace(data.SyndromeIntroduction))
        {
            unified.Diagnosis.Add(new UnifiedDiagnosisItem
            {
                Type = "syndrome",
                Name = data.SyndromeName,
                Description = data.SyndromeIntroduction ?? data.RiskWarning,
                Risk = string.IsNullOrWhiteSpace(data.RiskWarning) ? [] : [data.RiskWarning],
                Evidence = evidence
            });
        }
        else if (!string.IsNullOrWhiteSpace(data.RiskWarning))
        {
            unified.Diagnosis.Add(new UnifiedDiagnosisItem
            {
                Type = "risk",
                Name = "风险提示",
                Description = data.RiskWarning,
                Risk = [data.RiskWarning],
                Evidence = evidence
            });
        }

        if (!string.IsNullOrWhiteSpace(data.TypicalSymptom))
        {
            unified.Summary.MainConclusion = string.IsNullOrWhiteSpace(unified.Summary.MainConclusion)
                ? data.TypicalSymptom
                : $"{unified.Summary.MainConclusion}；{data.TypicalSymptom}";
        }
    }

    private static void MapAdvices(UnifiedHealthResponse unified, ApiAdviceCollection? advices)
    {
        if (advices is null)
        {
            return;
        }

        DiagnosisMappingHelper.MapMacrocuraAdviceBucket(unified.Advices, "food", advices.Food);
        DiagnosisMappingHelper.MapMacrocuraAdviceBucket(unified.Advices, "music", advices.Music);
        DiagnosisMappingHelper.MapMacrocuraAdviceBucket(unified.Advices, "sleep", advices.Sleep);
        DiagnosisMappingHelper.MapMacrocuraAdviceBucket(unified.Advices, "sport", advices.Sport);
        DiagnosisMappingHelper.MapMacrocuraAdviceBucket(unified.Advices, "treatment", advices.Treatment);
    }

    private static void MapDetectionModule(UnifiedHealthResponse unified, MacrocuraDataDto data)
    {
        var matches = data.TfDetectMatches;
        if (matches.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return;
        }

        if (matches.ValueKind == JsonValueKind.Object && !matches.TryGetProperty("detect_boxes", out _))
        {
            return;
        }

        try
        {
            unified.Modules["detection"] = DiagnosisMappingHelper.JsonElementToObject(matches);
        }
        catch (InvalidOperationException)
        {
            // 忽略失效的 JsonElement
        }
    }
}
