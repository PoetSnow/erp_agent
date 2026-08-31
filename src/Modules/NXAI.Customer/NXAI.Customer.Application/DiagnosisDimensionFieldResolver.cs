namespace NXAI.Customer.Application;

/// <summary>
/// 推荐类型业务字段推导（不含 Unified JSON 字段映射，该映射在平台诊测层实现）
/// </summary>
internal static class DiagnosisDimensionFieldResolver
{
    public static void ApplyFromMedicalDict(DiagnosisMatchDimensionCreationDto input, MedicalDict dict)
    {
        input.Code = BuildDimensionCode(dict.Code, input.Modality);
        input.ReportFieldKey = string.Empty;
        input.Cardinality = dict.Cardinality == 2 ? 2 : 1;
        input.ValueSource = 1;
        input.SortNo = input.Cardinality == 2 ? 50 : 10;
    }

    public static bool MatchesModality(MedicalDict dict, string modality)
    {
        if (dict.Modality.IsNullOrWhiteSpace())
        {
            return true;
        }

        return string.Equals(dict.Modality, modality, StringComparison.OrdinalIgnoreCase);
    }

    private static string BuildDimensionCode(string dictCode, string modality)
    {
        var code = dictCode.Trim();
        var mod = modality.Trim();
        if (code.Length == 0)
        {
            return mod;
        }

        if (code.EndsWith($"_{mod}", StringComparison.OrdinalIgnoreCase))
        {
            return code;
        }

        return $"{code}_{mod}";
    }
}
