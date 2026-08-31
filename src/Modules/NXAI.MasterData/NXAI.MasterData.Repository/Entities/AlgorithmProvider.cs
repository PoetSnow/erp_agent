using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 算法 Provider 定义
/// </summary>
public class AlgorithmProvider : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 128;
    /// <summary>Endpoint最大长度。</summary>
    public static readonly int Endpoint_MaxLength = 512;
    /// <summary>Config JSON最大长度。</summary>
    public static readonly int ConfigJson_MaxLength = 4000;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>编码。</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称。</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Modality。</summary>
    public int Modality { get; set; }
    /// <summary>Endpoint。</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>Config JSON。</summary>
    public string ConfigJson { get; set; } = string.Empty;
    /// <summary>状态。</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
