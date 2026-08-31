namespace NXAI.Product.Application.Contracts.Dtos;

/// <summary>
/// 产品创建参数
/// </summary>
public class ProductCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>供应来源（1=外购，2=自制，3=外购+自制）</summary>
    public int SupplySource { get; set; } = (int)Enums.ProductSupplySource.Purchased;
    /// <summary>基本计量单位 Id</summary>
    public long BaseUomId { get; set; }
    /// <summary>默认供应商 Id</summary>
    public long? DefaultSupplierId { get; set; }
    /// <summary>是否可采购</summary>
    public bool IsPurchasable { get; set; }
    /// <summary>是否可生产</summary>
    public bool IsProducible { get; set; }
    /// <summary>是否可库存</summary>
    public bool IsStockable { get; set; } = true;
    /// <summary>是否序列号管理（销售出库须录 SN）</summary>
    public bool IsSerialManaged { get; set; }
    /// <summary>是否可销售</summary>
    public bool IsSaleable { get; set; } = true;
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 产品更新参数
/// </summary>
public class ProductUpdationDto : ProductCreationDto;

/// <summary>
/// 产品详情
/// </summary>
[Serializable]
public class ProductDto : ProductCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>基本单位名称（展示，只读）</summary>
    public string BaseUomName { get; set; } = string.Empty;

    /// <summary>基本单位符号（展示，只读）</summary>
    public string BaseUomSymbol { get; set; } = string.Empty;
}
