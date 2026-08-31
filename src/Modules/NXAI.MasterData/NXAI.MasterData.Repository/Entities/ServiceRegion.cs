using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 服务区域（决定 Device/API Host 与 App UI 配置）
/// </summary>
public class ServiceRegion : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 16;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;
    /// <summary>Api Base Url最大长度。</summary>
    public static readonly int ApiBaseUrl_MaxLength = 256;
    /// <summary>Portal Base Url最大长度。</summary>
    public static readonly int PortalBaseUrl_MaxLength = 256;
    /// <summary>App Ui Profile最大长度。</summary>
    public static readonly int AppUiProfile_MaxLength = 4000;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>编码。</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称。</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Api Base Url。</summary>
    public string ApiBaseUrl { get; set; } = string.Empty;
    /// <summary>Portal Base Url。</summary>
    public string PortalBaseUrl { get; set; } = string.Empty;
    /// <summary>App Ui Profile。</summary>
    public string AppUiProfile { get; set; } = string.Empty;
    /// <summary>是否Default。</summary>
    public bool IsDefault { get; set; }
    /// <summary>状态。</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
