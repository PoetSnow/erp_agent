using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates;

/// <summary>
/// 舌诊主记录聚合根（dx_tongue_diagnosis）。
/// </summary>
public class TongueDiagnosis : EfFullAuditEntity
{
    public long DeviceId { get; set; }
    public long ServiceRegionId { get; set; }
    public string ServiceRegionName { get; set; } = string.Empty;
    public long AlgorithmId { get; set; }

    /// <summary>0=草稿，2=成功，3=失败，101=识别中。</summary>
    public int Status { get; set; }

    public long PatientId { get; set; }

    /// <summary>舌面图 URL。</summary>
    public required string ImageFront { get; set; }

    /// <summary>舌底图 URL。</summary>
    public string ImageBottom { get; set; } = string.Empty;

    public string PlatformId { get; set; } = string.Empty;
    public string PlatformStatus { get; set; } = string.Empty;
    public string FailReason { get; set; } = string.Empty;
    public string? ReportRawJson { get; set; }
    public string Remark { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }

    public static TongueDiagnosis CreateDraft(
        long id,
        long deviceId,
        long serviceRegionId,
        string serviceRegionName,
        long algorithmId,
        long patientId,
        string imageFront,
        string imageBottom,
        string remark) =>
        new()
        {
            Id = id,
            DeviceId = deviceId,
            ServiceRegionId = serviceRegionId,
            ServiceRegionName = serviceRegionName,
            AlgorithmId = algorithmId,
            Status = 0,
            PatientId = patientId,
            ImageFront = imageFront,
            ImageBottom = imageBottom,
            Remark = remark
        };

    public void MarkRecognizing() => Status = 101;

    public void MarkFailed(string reason)
    {
        Status = 3;
        FailReason = reason;
    }
}
