namespace NXAI.Product.Application.Contracts.Dtos;

/// <summary>
/// BOM 明细创建参数
/// </summary>
public class BomLineCreationDto : InputDto
{
    /// <summary>BOM Id</summary>
    public long BomId { get; set; }
    /// <summary>行类型（1=物料，2=产品）</summary>
    public int LineType { get; set; } = (int)Enums.BomLineType.Material;
    /// <summary>物料 Id</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id</summary>
    public long? ProductId { get; set; }
    /// <summary>用量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>损耗率</summary>
    public decimal LossRate { get; set; }
    /// <summary>是否可选件</summary>
    public bool IsOptional { get; set; }
    /// <summary>排序号</summary>
    public int SortNo { get; set; }
}

/// <summary>
/// BOM 明细更新参数
/// </summary>
public class BomLineUpdationDto : BomLineCreationDto;

/// <summary>
/// BOM 明细详情
/// </summary>
[Serializable]
public class BomLineDto : BomLineCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>物料编码（展示，只读）</summary>
    public string MaterialCode { get; set; } = string.Empty;
    /// <summary>物料名称（展示，只读）</summary>
    public string MaterialName { get; set; } = string.Empty;
    /// <summary>产品编码（展示，只读）</summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>产品名称（展示，只读）</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>单位名称（展示，只读）</summary>
    public string UomName { get; set; } = string.Empty;
    /// <summary>单位符号（展示，只读）</summary>
    public string UomSymbol { get; set; } = string.Empty;
}
