using System.Text.Json;
using NXAI.AI.Integration.Adapters;
using NXAI.AI.Integration.Adapters.Unified;

namespace NXAI.AI.Integration.Adapters;

/// <summary>算法 B �?统一模型（MVP：兼容厂�?data 与前�?result 两种外壳�?/summary>
public class VendorBAdapter : IDiagnosisAdapter
{
    public string Algorithm => "B";

    public bool CanHandle(string algorithm) =>
        string.Equals(algorithm, "B", StringComparison.OrdinalIgnoreCase);

    public UnifiedHealthResponse Adapt(JsonElement payload, string modality, bool includeRaw)
    {
        var data = ExtractDataRoot(payload);
        var normalizedModality = DiagnosisModality.Normalize(modality);
        var isFace = DiagnosisModality.IsFace(normalizedModality);
        var code = DiagnosisMappingHelper.GetString(payload, "code") ?? "0000";
        // 业务请求 0000；回调通知 code 可能�?0
        var success = code is "0000" or "200" or "0"
            || payload.TryGetProperty("success", out var s) && s.GetBoolean();

        var unified = new UnifiedHealthResponse
        {
            Meta = new UnifiedMeta
            {
                Type = normalizedModality,
                Algorithm = "B",
                AlgorithmVersion = "vendor-b-mvp",
                Success = success,
                Code = code,
                Message = DiagnosisMappingHelper.GetString(payload, "msg", "message"),
                RecordId = DiagnosisMappingHelper.GetString(data, "id", "faceId", "uuid"),
                CreateTime = DiagnosisMappingHelper.GetString(data, "create_time", "createTime"),
                Score = DiagnosisMappingHelper.GetDouble(data, "medicine_total", "medicineTotal", "score")
            }
        };

        unified.Modules["modality"] = normalizedModality;
        unified.Modules["modalityLabel"] = isFace ? "面诊" : "舌诊";

        if (isFace)
        {
            AdaptFace(unified, data);
        }
        else
        {
            AdaptTongue(unified, data);
        }

        unified.Summary.HealthScore = unified.Meta.Score;

        if (includeRaw)
        {
            unified.Raw = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["algorithmB"] = DiagnosisMappingHelper.JsonElementToObject(payload)
            };
        }

        return unified;
    }

    private static JsonElement ExtractDataRoot(JsonElement payload)
    {
        if (payload.TryGetProperty("result", out var result))
        {
            return result;
        }

        if (payload.TryGetProperty("data", out var data))
        {
            if (data.TryGetProperty("faceFinal", out var faceFinal))
            {
                return faceFinal;
            }

            return data;
        }

        return payload;
    }

    private static void AdaptTongue(UnifiedHealthResponse unified, JsonElement data)
    {
        unified.Meta.Images = new UnifiedImages
        {
            Front = DiagnosisMappingHelper.GetString(data, "tongueImage", "tongue_front_img", "tongueFrontImgPath"),
            Bottom = DiagnosisMappingHelper.GetString(data, "subImage", "tongue_bottom_img", "tongueBottomImgPath")
        };

        unified.Summary.Result = DiagnosisMappingHelper.GetString(data, "result");
        unified.Summary.MainConclusion = unified.Summary.Result;
        unified.Summary.MainOrgan = null;

        var explanation = DiagnosisMappingHelper.GetString(data, "explanation");
        if (!string.IsNullOrWhiteSpace(explanation))
        {
            unified.Diagnosis.Add(new UnifiedDiagnosisItem
            {
                Type = "syndrome",
                Name = unified.Summary.Result,
                Description = explanation
            });
        }

        MapTongueColourObject(unified, data, "tongueColour", "tonguecolour_type", "tonguecolour_explain", "舌色");
        MapTongueColourObject(unified, data, "tongueFurColour", "tonguefurcolour_type", "tonguefurcolour_explain", "苔色");

        if (data.TryGetProperty("tongueShape", out var shapes) && shapes.ValueKind == JsonValueKind.Array)
        {
            foreach (var shape in shapes.EnumerateArray())
            {
                AddTypedFeature(unified,
                    "舌形",
                    DiagnosisMappingHelper.GetString(shape, "type"),
                    DiagnosisMappingHelper.GetString(shape, "explain"),
                    "tongueShape");
            }
        }

        if (data.TryGetProperty("tongueFurQuality", out var furQualities) && furQualities.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in furQualities.EnumerateArray())
            {
                AddTypedFeature(unified,
                    "舌苔",
                    DiagnosisMappingHelper.GetString(item, "type"),
                    DiagnosisMappingHelper.GetString(item, "explain"),
                    "tongueFurQuality");
            }
        }

        MapCorporeity(unified, data);
        MapTongueSuggest(unified, data);
        MapProgram(unified, data);

        unified.Modules["tongueSummary"] = new
        {
            subDiagProject = DiagnosisMappingHelper.GetString(data, "sub_diag_project", "subDiagProject"),
            subDiagProjectDetail = DiagnosisMappingHelper.GetString(data, "sub_diag_project_detail", "subDiagProjectDetail")
        };
    }

    private static void AdaptFace(UnifiedHealthResponse unified, JsonElement data)
    {
        unified.Meta.Images = new UnifiedImages
        {
            Front = DiagnosisMappingHelper.GetString(data, "faceImgPath"),
            Left = DiagnosisMappingHelper.GetString(data, "faceLeftImgPath"),
            Right = DiagnosisMappingHelper.GetString(data, "faceRightImgPath")
        };

        unified.Summary.MainConclusion = DiagnosisMappingHelper.GetString(data, "complexionBaseExplain");

        if (data.TryGetProperty("complexion", out var complexion))
        {
            unified.Summary.MainOrgan = DiagnosisMappingHelper.GetString(complexion, "affectingOrgan");
            unified.Summary.Result = DiagnosisMappingHelper.GetString(complexion, "result", "complexionDetail");
            AddModuleFeature(unified, "面色", complexion, "complexion");
            unified.Modules["faceColor"] = DiagnosisMappingHelper.JsonElementToObject(complexion);
        }

        if (data.TryGetProperty("eye", out var eye))
        {
            AddModuleFeature(unified, "眼部", eye, "eye");
            unified.Modules["eye"] = DiagnosisMappingHelper.JsonElementToObject(eye);
        }

        if (data.TryGetProperty("suggest", out var suggest))
        {
            DiagnosisMappingHelper.AddAdvice(unified.Advices, "medicine", "用药建议",
                DiagnosisMappingHelper.GetString(suggest, "medicine"));
            DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "饮食建议",
                DiagnosisMappingHelper.GetString(suggest, "food"));
        }

        if (data.TryGetProperty("program", out var program))
        {
            MapProgram(unified, program);
            unified.Modules["program"] = DiagnosisMappingHelper.JsonElementToObject(program);
        }
    }

    private static void MapCorporeity(UnifiedHealthResponse unified, JsonElement data)
    {
        JsonElement? listElement = null;
        if (data.TryGetProperty("corporeityResult", out var corp))
        {
            listElement = corp.ValueKind == JsonValueKind.Array ? corp : null;
            if (corp.ValueKind == JsonValueKind.Object && corp.TryGetProperty("resultList", out var resultList))
            {
                listElement = resultList;
            }
        }

        if (listElement is null || listElement.Value.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        foreach (var item in listElement.Value.EnumerateArray())
        {
            unified.Constitution.Add(new UnifiedConstitutionItem
            {
                Code = DiagnosisMappingHelper.GetString(item, "type_code", "typeCode"),
                Name = DiagnosisMappingHelper.GetString(item, "type_name", "typeName") ?? "",
                Level = DiagnosisMappingHelper.GetString(item, "direction_name", "directionName"),
                Features = DiagnosisMappingHelper.GetString(item, "features"),
                CommonDiseases = DiagnosisMappingHelper.GetString(item, "common_diseases", "commonDiseases"),
                Conditioning = DiagnosisMappingHelper.GetString(item, "conditioning"),
                Diet = new UnifiedConstitutionDiet
                {
                    Recommend = FilterNonEmpty(
                        DiagnosisMappingHelper.GetString(item, "dietary_advice_suitable", "dietaryAdviceSuitable")),
                    Avoid = FilterNonEmpty(
                        DiagnosisMappingHelper.GetString(item, "dietary_advice_avoid", "dietaryAdviceAvoid"))
                }
            });
        }

        unified.Summary.Keywords = unified.Constitution.Select(c => c.Name).Where(n => !string.IsNullOrWhiteSpace(n)).ToList()!;
    }

    private static List<string> FilterNonEmpty(string? text) =>
        string.IsNullOrWhiteSpace(text) ? [] : [text];

    private static void MapTongueSuggest(UnifiedHealthResponse unified, JsonElement data)
    {
        if (data.TryGetProperty("suggest", out var suggest))
        {
            DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "宜食",
                DiagnosisMappingHelper.GetString(suggest, "foodBetter"));
            DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "忌食",
                DiagnosisMappingHelper.GetString(suggest, "foodWorse"));
            DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "食疗",
                DiagnosisMappingHelper.GetString(suggest, "food"));
            DiagnosisMappingHelper.AddAdvice(unified.Advices, "medicine", "用药",
                DiagnosisMappingHelper.GetString(suggest, "medicine"));
            return;
        }

        DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "宜食",
            DiagnosisMappingHelper.GetString(data, "food_better", "foodBetter"));
        DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "忌食",
            DiagnosisMappingHelper.GetString(data, "food_worse", "foodWorse"));
        DiagnosisMappingHelper.AddAdvice(unified.Advices, "diet", "食疗",
            DiagnosisMappingHelper.GetString(data, "food"));
        DiagnosisMappingHelper.AddAdvice(unified.Advices, "medicine", "用药",
            DiagnosisMappingHelper.GetString(data, "medicine"));
    }

    private static void MapProgram(UnifiedHealthResponse unified, JsonElement programOrData)
    {
        var program = programOrData.TryGetProperty("program", out var nested) ? nested : programOrData;
        var diseaseTags = DiagnosisMappingHelper.GetString(program, "disease_tags", "diseaseTags");
        if (!string.IsNullOrWhiteSpace(diseaseTags))
        {
            unified.Diagnosis.Add(new UnifiedDiagnosisItem
            {
                Type = "syndrome",
                Name = diseaseTags,
                Description = DiagnosisMappingHelper.GetString(program, "symptoms_introduction", "symptomsIntroduction")
            });
        }

        DiagnosisMappingHelper.AddAdvice(unified.Advices, "other", "证候说�?,
            DiagnosisMappingHelper.GetString(program, "symptoms_introduction", "symptomsIntroduction"));
        DiagnosisMappingHelper.AddAdvice(unified.Advices, "other", "备注",
            DiagnosisMappingHelper.GetString(program, "remarks"));

        unified.Modules["program"] = DiagnosisMappingHelper.JsonElementToObject(program);
    }

    private static void MapTongueColourObject(
        UnifiedHealthResponse unified,
        JsonElement data,
        string objectName,
        string flatTypeName,
        string flatExplainName,
        string group)
    {
        if (data.TryGetProperty(objectName, out var obj) && obj.ValueKind == JsonValueKind.Object)
        {
            AddTypedFeature(unified, group,
                DiagnosisMappingHelper.GetString(obj, "type"),
                DiagnosisMappingHelper.GetString(obj, "explain"),
                objectName);
            return;
        }

        AddTypedFeature(unified, group,
            DiagnosisMappingHelper.GetString(data, flatTypeName, objectName, "type"),
            DiagnosisMappingHelper.GetString(data, flatExplainName, "explain"),
            objectName);
    }

    private static void AddTypedFeature(UnifiedHealthResponse unified, string group, string? name, string? description, string field)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        unified.Features.Add(new UnifiedFeatureItem
        {
            Code = DiagnosisMappingHelper.ToFeatureCode("舌部", group, name),
            Category = "舌部",
            Group = group,
            Name = name,
            Status = "abnormal",
            Description = description,
            Source = new UnifiedFeatureSource { Algorithm = "B", Field = field }
        });
    }

    private static void AddModuleFeature(UnifiedHealthResponse unified, string group, JsonElement module, string field)
    {
        var name = DiagnosisMappingHelper.GetString(module, "result", "complexionDetail", "type") ?? group;
        unified.Features.Add(new UnifiedFeatureItem
        {
            Code = DiagnosisMappingHelper.ToFeatureCode("面部", group, name),
            Category = "面部",
            Group = group,
            Name = name,
            Status = DiagnosisMappingHelper.NormalizeStatus(DiagnosisMappingHelper.GetString(module, "result")),
            Description = DiagnosisMappingHelper.GetString(module, "diagnosticAnalysis", "eyeDiagnosticAnalysis", "explain"),
            RelatedOrgans = FilterNonEmpty(DiagnosisMappingHelper.GetString(module, "affectingOrgan")),
            Source = new UnifiedFeatureSource { Algorithm = "B", Field = field }
        });
    }
}
