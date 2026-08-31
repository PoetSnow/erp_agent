using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Services;

internal static class FaceTongueAnalyzeMeta
{
    public static void Apply(
        UnifiedHealthResponse unified,
        long sessionId,
        string? front,
        string? bottom = null)
    {
        unified.Meta.RecordId = sessionId.ToString();
        unified.Meta.Images ??= new UnifiedImages();
        unified.Meta.Images.Front ??= front;
        if (bottom is not null)
        {
            unified.Meta.Images.Bottom ??= bottom;
        }
    }

    public static void Apply(
        UnifiedHealthResponse unified,
        DiagnosisAnalyzeRequested message,
        string? front,
        string? bottom = null) =>
        Apply(unified, message.SessionId, front, bottom);
}
