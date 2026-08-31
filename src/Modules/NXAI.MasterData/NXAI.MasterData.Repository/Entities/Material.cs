using NXAI.Infra.Repository;

namespace NXAI.MasterData.Repository.Entities;

/// <summary>
/// 物料主档
/// </summary>
public class Material : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 128;
    /// <summary>Short Name最大长度。</summary>
    public static readonly int ShortName_MaxLength = 64;
    /// <summary>Spec最大长度。</summary>
    public static readonly int Spec_MaxLength = 256;
    /// <summary>Brand最大长度。</summary>
    public static readonly int Brand_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>
    /// 物料编码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 物料名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 简称
    /// </summary>
    public string ShortName { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（见 Application.Contracts.Enums.MaterialType）
    /// </summary>
    public int MaterialType { get; set; }

    /// <summary>
    /// 分类 Id
    /// </summary>
    public long CategoryId { get; set; }

    /// <summary>
    /// 规格
    /// </summary>
    public string Spec { get; set; } = string.Empty;

    /// <summary>
    /// 品牌
    /// </summary>
    public string Brand { get; set; } = string.Empty;

    /// <summary>
    /// 基本单位 Id
    /// </summary>
    public long BaseUomId { get; set; }

    /// <summary>
    /// 是否批次管理
    /// </summary>
    public bool IsBatchManaged { get; set; }

    /// <summary>
    /// 是否序列号管理
    /// </summary>
    public bool IsSerialManaged { get; set; }

    /// <summary>
    /// 可采购
    /// </summary>
    public bool IsPurchasable { get; set; }

    /// <summary>
    /// 可生产
    /// </summary>
    public bool IsProducible { get; set; }

    /// <summary>
    /// 可库存
    /// </summary>
    public bool IsStockable { get; set; }

    /// <summary>
    /// 可销售
    /// </summary>
    public bool IsSaleable { get; set; }

    /// <summary>
    /// 默认供应商 Id
    /// </summary>
    public long? DefaultSupplierId { get; set; }

    /// <summary>
    /// 保质期（天）
    /// </summary>
    public int? ShelfLifeDays { get; set; }

    /// <summary>
    /// 安全库存参考值
    /// </summary>
    public decimal? SafetyStockQty { get; set; }

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
