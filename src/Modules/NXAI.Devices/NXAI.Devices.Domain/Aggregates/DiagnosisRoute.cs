using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates;

/// <summary>诊测查询路由（dx_diagnosis_route，Id = route_id）。</summary>
public class DiagnosisRoute : EfEntity
{
    public string Modality { get; set; } = string.Empty;
    public int Storage { get; set; } = 1;
    public long? NewId { get; set; }
    public long? DeviceId { get; set; }
    public string? Algorithm { get; set; }
    public int? Status { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public DateTime ModifyTime { get; set; } = DateTime.UtcNow;
}
