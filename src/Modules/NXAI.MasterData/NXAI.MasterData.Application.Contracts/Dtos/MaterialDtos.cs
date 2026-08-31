using NXAI.MasterData.Application.Contracts.Enums;

namespace NXAI.MasterData.Application.Contracts.Dtos;

/// <summary>
/// 物料创建参数
/// </summary>
public class MaterialCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>简称</summary>
    public string ShortName { get; set; } = string.Empty;
    /// <summary>物料类型</summary>
    public MaterialType MaterialType { get; set; }
    /// <summary>分类 Id</summary>
    public long CategoryId { get; set; }
    /// <summary>规格型号</summary>
    public string Spec { get; set; } = string.Empty;
    /// <summary>品牌</summary>
    public string Brand { get; set; } = string.Empty;
    /// <summary>基本计量单位 Id</summary>
    public long BaseUomId { get; set; }
    /// <summary>是否批次管理</summary>
    public bool IsBatchManaged { get; set; }
    /// <summary>是否序列号管理</summary>
    public bool IsSerialManaged { get; set; }
    /// <summary>是否可采购</summary>
    public bool IsPurchasable { get; set; }
    /// <summary>是否可生产</summary>
    public bool IsProducible { get; set; }
    /// <summary>是否可库存</summary>
    public bool IsStockable { get; set; }
    /// <summary>是否可销售</summary>
    public bool IsSaleable { get; set; }
    /// <summary>默认供应商 Id</summary>
    public long? DefaultSupplierId { get; set; }
    /// <summary>保质期（天）</summary>
    public int? ShelfLifeDays { get; set; }
    /// <summary>安全库存数量</summary>
    public decimal? SafetyStockQty { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 物料更新参数
/// </summary>
public class MaterialUpdationDto : MaterialCreationDto;

[Serializable]
/// <summary>
/// 物料详情
/// </summary>
public class MaterialDto : MaterialCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
}
