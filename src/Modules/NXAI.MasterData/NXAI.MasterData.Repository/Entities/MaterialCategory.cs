using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 物料分类
/// </summary>
public class MaterialCategory : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;

    /// <summary>
    /// 上级分类 Id
    /// </summary>
    public long ParentId { get; set; }

    /// <summary>
    /// 分类编码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 分类名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 层级（0 为一级）
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 限制物料类型（可选，见 Application.Contracts.Enums.MaterialType）
    /// </summary>
    public int? MaterialType { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    public int Ordinal { get; set; }

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
