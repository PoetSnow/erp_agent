using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates;

/// <summary>
/// 面诊主记录聚合根（dx_face_diagnosis）。
/// </summary>
public class FaceDiagnosis : EfFullAuditEntity
{
    /// <summary>所属设备 Id。</summary>
    public long DeviceId { get; set; }

    /// <summary>服务区域 Id（市场，取自设备档案 dev_device.serviceregionid）。</summary>
    public long ServiceRegionId { get; set; }

    /// <summary>服务区域名称快照（落库时写入，便于列表展示）。</summary>
    public string ServiceRegionName { get; set; } = string.Empty;

    /// <summary>生效算法配置 Id（md_algorithm_config.id）。</summary>
    public long AlgorithmId { get; set; }

    /// <summary>
    /// 业务状态：
    /// 0=草稿，2=成功，3=失败，101=识别中。
    /// </summary>
    public int Status { get; set; }

    /// <summary>就诊人 Id（dev_patient.id）。</summary>
    public long PatientId { get; set; }

    /// <summary>诊断部位 Id（客户端传入，对应基础资料部位字典）。</summary>
    public long BodyPartId { get; set; }

    /// <summary>正面照 URL。</summary>
    public required string ImageFront { get; set; }

    /// <summary>左侧照 URL。</summary>
    public string ImageLeft { get; set; } = string.Empty;

    /// <summary>右侧照 URL。</summary>
    public string ImageRight { get; set; } = string.Empty;

    /// <summary>厂商/平台业务 Id（首轮回调后回填）。</summary>
    public string PlatformId { get; set; } = string.Empty;

    /// <summary>厂商/平台业务状态。</summary>
    public string PlatformStatus { get; set; } = string.Empty;

    /// <summary>失败原因。</summary>
    public string FailReason { get; set; } = string.Empty;

    /// <summary>厂商终轮原始报告 JSON（蒸馏前）。</summary>
    public string? ReportRawJson { get; set; }

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>完成时间。</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// 创建草稿面诊记录（领域工厂方法）。
    /// </summary>
    public static FaceDiagnosis CreateDraft(
        long id,
        long deviceId,
        long serviceRegionId,
        string serviceRegionName,
        long algorithmId,
        long patientId,
        string imageFront,
        string imageLeft,
        string imageRight,
        string remark)
    {
        return new FaceDiagnosis
        {
            Id = id,
            DeviceId = deviceId,
            ServiceRegionId = serviceRegionId,
            ServiceRegionName = serviceRegionName,
            AlgorithmId = algorithmId,
            Status = 0,
            PatientId = patientId,
            ImageFront = imageFront,
            ImageLeft = imageLeft,
            ImageRight = imageRight,
            Remark = remark
        };
    }

    /// <summary>标记为识别中（已触发厂商首轮请求）。</summary>
    public void MarkRecognizing() => Status = 101;

    /// <summary>标记为失败。</summary>
    public void MarkFailed(string reason)
    {
        Status = 3;
        FailReason = reason;
    }
}
