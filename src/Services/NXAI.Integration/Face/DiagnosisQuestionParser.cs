using System.Text.Json;
using NXAI.Integration.Application.Messages;

namespace NXAI.Integration.Application.Face;

internal static class DiagnosisQuestionParser
{
    public static bool TryParseAlgorithmAQuestions(JsonElement root, out string? sessionId, out List<DiagnosisQuestionDto> questions)
    {
        sessionId = null;
        questions = [];

        if (!root.TryGetProperty("data", out var data))
        {
            return false;
        }

        if (data.TryGetProperty("session_id", out var sid))
        {
            sessionId = sid.GetString();
        }

        if (!data.TryGetProperty("inquiry_questions", out var inquiry)
            || inquiry.ValueKind != JsonValueKind.Array
            || inquiry.GetArrayLength() == 0)
        {
            return false;
        }

        var order = 0;
        foreach (var q in inquiry.EnumerateArray())
        {
            var name = q.TryGetProperty("name", out var n) ? n.GetString() : null;
            var value = q.TryGetProperty("value", out var v) ? v.GetString() : null;
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            questions.Add(new DiagnosisQuestionDto
            {
                SubjectId = $"A_{order}",
                Title = name!,
                Options =
                [
                    new DiagnosisAnswerOptionDto
                    {
                        AnswerCode = value ?? string.Empty,
                        AnswerText = name!
                    }
                ]
            });
            order++;
        }

        return questions.Count > 0;
    }

    public static bool IsAlgorithmAFinalReport(JsonElement root)
    {
        if (!root.TryGetProperty("data", out var data))
        {
            return false;
        }

        if (data.TryGetProperty("inquiry_questions", out _))
        {
            return false;
        }

        return data.TryGetProperty("features", out var features)
               && features.ValueKind == JsonValueKind.Array
               && features.GetArrayLength() > 0;
    }
}
