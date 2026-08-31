namespace NXAI.Product.Application.Contracts.Dtos;

/// <summary>
/// BOM 创建参数
/// </summary>
public class BomCreationDto : InputDto
{
    /// <summary>编码</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>版本号</summary>
    public string Version { get; set; } = string.Empty;
    /// <summary>BOM 类型（1=生产，2=销售套装）</summary>
    public int BomType { get; set; } = (int)Enums.BomType.Manufacturing;
    /// <summary>产出成品 Id</summary>
    public long? OutputProductId { get; set; }
    /// <summary>是否默认版本</summary>
    public bool IsDefault { get; set; }
    /// <summary>生效开始日期</summary>
    public DateTime? EffectiveFrom { get; set; }
    /// <summary>生效结束日期</summary>
    public DateTime? EffectiveTo { get; set; }
    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// BOM 更新参数
/// </summary>
public class BomUpdationDto : BomCreationDto;

/// <summary>
/// BOM 详情
/// </summary>
[Serializable]
public class BomDto : BomCreationDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }

    /// <summary>产出成品编码（展示，只读）</summary>
    public string OutputProductCode { get; set; } = string.Empty;

    /// <summary>产出成品名称（展示，只读）</summary>
    public string OutputProductName { get; set; } = string.Empty;
}
