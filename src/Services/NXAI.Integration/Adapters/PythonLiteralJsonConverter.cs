using System.Text;
using System.Text.Json;

namespace NXAI.AI.Integration.Adapters;

/// <summary>
/// 将 ai.mdc 中常见的 Python 字典字面量（单引号）转为 JSON。
/// </summary>
public static class PythonLiteralJsonConverter
{
    public static bool LooksLikePythonDict(string text)
    {
        var t = text.Trim();
        if (!t.StartsWith('{'))
        {
            return false;
        }

        if (t.Contains("\"code\"", StringComparison.Ordinal) || t.Contains("\"data\"", StringComparison.Ordinal))
        {
            return false;
        }

        return t.Contains('\'');
    }

    public static string ToJson(string pythonDict)
    {
        var sb = new StringBuilder(pythonDict.Length + 64);
        var inString = false;

        for (var i = 0; i < pythonDict.Length; i++)
        {
            var c = pythonDict[i];

            if (inString)
            {
                if (c == '\\' && i + 1 < pythonDict.Length)
                {
                    sb.Append(c);
                    sb.Append(pythonDict[++i]);
                    continue;
                }

                if (c == '\'')
                {
                    inString = false;
                    sb.Append('"');
                    continue;
                }

                if (c == '"')
                {
                    sb.Append("\\\"");
                    continue;
                }

                if (c == '\r')
                {
                    continue;
                }

                if (c == '\n')
                {
                    sb.Append("\\n");
                    continue;
                }

                sb.Append(c);
                continue;
            }

            if (c == '\'')
            {
                inString = true;
                sb.Append('"');
                continue;
            }

            if (TryConsumeKeyword(pythonDict, ref i, "True", "true", sb)
                || TryConsumeKeyword(pythonDict, ref i, "False", "false", sb)
                || TryConsumeKeyword(pythonDict, ref i, "None", "null", sb))
            {
                continue;
            }

            sb.Append(c);
        }

        return sb.ToString();
    }

    public static JsonDocument ParseToDocument(string body)
    {
        body = body.Trim();
        if (body.Length == 0)
        {
            throw new JsonException("请求体为空。");
        }

        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException) when (LooksLikePythonDict(body))
        {
            var json = ToJson(body);
            return JsonDocument.Parse(json);
        }
    }

    private static bool TryConsumeKeyword(string text, ref int index, string keyword, string json, StringBuilder sb)
    {
        if (!text.AsSpan(index).StartsWith(keyword, StringComparison.Ordinal))
        {
            return false;
        }

        var end = index + keyword.Length;
        if (end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] == '_'))
        {
            return false;
        }

        sb.Append(json);
        index = end - 1;
        return true;
    }
}
