using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates;

/// <summary>
/// 脉诊主记录聚合根（dx_pulse_diagnosis）。
/// </summary>
public class PulseDiagnosis : EfFullAuditEntity
{
    public long DeviceId { get; set; }
    public long ServiceRegionId { get; set; }
    public string ServiceRegionName { get; set; } = string.Empty;
    public long AlgorithmId { get; set; }

    /// <summary>0=草稿，2=成功，3=失败，101=识别中。</summary>
    public int Status { get; set; }

    public long PatientId { get; set; }

    /// <summary>诊断部位 Id（客户端传入，对应基础资料部位字典）。</summary>
    public long BodyPartId { get; set; }

    /// <summary>脉诊原始 JSON。</summary>
    public required string PulsePayloadJson { get; set; }

    public string? PulseLeftJson { get; set; }
    public string? PulseRightJson { get; set; }

    public string PlatformId { get; set; } = string.Empty;
    public string PlatformStatus { get; set; } = string.Empty;
    public string FailReason { get; set; } = string.Empty;
    public string? ReportRawJson { get; set; }
    public string Remark { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }

    public static PulseDiagnosis CreateDraft(
        long id,
        long deviceId,
        long serviceRegionId,
        string serviceRegionName,
        long algorithmId,
        long patientId,
        long bodyPartId,
        string pulsePayloadJson,
        string? pulseLeftJson,
        string? pulseRightJson,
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
            BodyPartId = bodyPartId,
            PulsePayloadJson = pulsePayloadJson,
            PulseLeftJson = pulseLeftJson,
            PulseRightJson = pulseRightJson,
            Remark = remark
        };

    public void MarkRecognizing() => Status = 101;

    public void MarkFailed(string reason)
    {
        Status = 3;
        FailReason = reason;
    }
}
