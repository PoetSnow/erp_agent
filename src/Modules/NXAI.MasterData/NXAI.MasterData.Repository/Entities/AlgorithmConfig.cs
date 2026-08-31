using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 服务区域算法切换配置（同区域同模态仅一条 Active）
/// </summary>
public class AlgorithmConfig : EfFullAuditEntity, ISoftDelete
{
    /// <summary>Provider Code最大长度。</summary>
    public static readonly int ProviderCode_MaxLength = 32;
    /// <summary>Provider Name最大长度。</summary>
    public static readonly int ProviderName_MaxLength = 128;
    /// <summary>Endpoint最大长度。</summary>
    public static readonly int Endpoint_MaxLength = 512;
    /// <summary>Config JSON最大长度。</summary>
    public static readonly int ConfigJson_MaxLength = 4000;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>Service Region Id。</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>Modality。</summary>
    public int Modality { get; set; }
    /// <summary>Algorithm Provider Id。</summary>
    public long AlgorithmProviderId { get; set; }
    /// <summary>Provider Code。</summary>
    public string ProviderCode { get; set; } = string.Empty;
    /// <summary>Provider Name。</summary>
    public string ProviderName { get; set; } = string.Empty;
    /// <summary>Endpoint。</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>Config JSON。</summary>
    public string ConfigJson { get; set; } = string.Empty;
    /// <summary>是否生效。</summary>
    public bool IsActive { get; set; }
    /// <summary>Effective From。</summary>
    public DateTime? EffectiveFrom { get; set; }
    /// <summary>Effective To。</summary>
    public DateTime? EffectiveTo { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
