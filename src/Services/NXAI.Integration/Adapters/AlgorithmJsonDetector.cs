using System.Text.Json;

namespace NXAI.Integration.Application.Adapters;

/// <summary>
/// 从算法原始 JSON 根节点推断算法类型（A/B）
/// </summary>
public static class AlgorithmJsonDetector
{
    public static bool IsWrapperRequest(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && (root.TryGetProperty("payload", out _)
            || root.TryGetProperty("payloadJson", out _));

    public static string InferAlgorithm(JsonElement root)
    {
        if (root.TryGetProperty("code", out var code))
        {
            if (code.ValueKind == JsonValueKind.Number)
            {
                if (code.TryGetInt32(out var n))
                {
                    if (n == 20000)
                    {
                        return "A";
                    }

                    if (n == 200)
                    {
                        return "B";
                    }
                }
            }
            else if (code.ValueKind == JsonValueKind.String)
            {
                var codeStr = code.GetString();
                if (codeStr is "0000" or "0")
                {
                    return "B";
                }
            }
        }

        if (root.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty("features", out _))
        {
            return "A";
        }

        if (root.TryGetProperty("result", out _))
        {
            return "B";
        }

        throw new NotSupportedException("无法从 JSON 推断算法类型，请通过 query 指定 ?algorithm=A 或 B。");
    }
}
