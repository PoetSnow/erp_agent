using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 服务区域 ASR API 配置
/// </summary>
public class AsrConfig : EfFullAuditEntity, ISoftDelete
{
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;
    /// <summary>Wss Url最大长度。</summary>
    public static readonly int WssUrl_MaxLength = 512;
    /// <summary>Http Endpoint最大长度。</summary>
    public static readonly int HttpEndpoint_MaxLength = 512;
    /// <summary>Config JSON最大长度。</summary>
    public static readonly int ConfigJson_MaxLength = 4000;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>Service Region Id。</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>名称。</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Wss Url。</summary>
    public string WssUrl { get; set; } = string.Empty;
    /// <summary>Http Endpoint。</summary>
    public string HttpEndpoint { get; set; } = string.Empty;
    /// <summary>Config JSON。</summary>
    public string ConfigJson { get; set; } = string.Empty;
    /// <summary>是否生效。</summary>
    public bool IsActive { get; set; } = true;
    /// <summary>状态。</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
