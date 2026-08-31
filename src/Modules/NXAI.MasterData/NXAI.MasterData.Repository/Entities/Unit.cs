using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 计量单位
/// </summary>
public class Unit : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 16;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 32;
    /// <summary>Symbol最大长度。</summary>
    public static readonly int Symbol_MaxLength = 16;

    /// <summary>
    /// 单位编码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 单位名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 符号（如 pcs、kg）
    /// </summary>
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
